# TechAdvisor AI — Local AI Assistant Architectural Design

**Milestone 2 · Section 3 · Assignment M2-S3-A1**  
**Version:** 1.0 · **Date:** 1 January 2027 · **Status:** Proposed for review

## 1. Purpose and scope

Introduce a technical question-answering capability into the existing .NET Clean Architecture modular monolith. A user submits a question and receives a generated answer. The capability must be optional, testable without a live model, and independent of the chosen inference provider. It must not compromise existing Catalogue, Inventory, Customers, Cart or Ordering workflows.

Section 3 delivers single-turn, non-streaming inference. Conversation persistence, streaming, prompt engineering beyond a minimal system instruction, tool calling, RAG, OpenAI integration and production hardening are deferred to their appropriate later stages. No new microservice or database is required.

## 2. Verified local inference baseline

| Setting | Value |
|---|---|
| Ollama version (user reported) | 0.40.26 |
| Hardware | Apple M1 Pro, 16 GB unified memory |
| Model | qwen3:4b, Q4_K_M |
| Loaded model size | 3.2 GB |
| GPU offloading | 100% |
| Active context | 4096 tokens |
| Measured decode throughput | Approximately 43–44 tokens/s |
| Thinking metadata | values: [true], default: true |
| Thinking | Enabled |
| Temperature | 0.2 (provisional) |
| Maximum generated tokens | 2048 (provisional) |
| Streaming | false |
| Native host URL | http://localhost:11434 |
| Residency | Ollama default |

The successful thinking-enabled experiment returned separate thinking and content fields, a normal stop reason, and a complete answer in 11.089 seconds (warm model). Earlier thinking-disabled experiments leaked reasoning into content; one was truncated. The exact internal cause is not established. Use the advertised supported thinking configuration and do not strip reasoning tags manually. These measurements are not production latency guarantees.

## 3. Architecture and dependency direction

```mermaid
flowchart TD
    UI[React UI] --> API[API endpoint]
    API --> UC[Application assistant use case]
    UC --> PORT[Application-owned AI service interface]
    INF[Infrastructure Ollama adapter] -. implements .-> PORT
    DIS[Disabled implementation] -. implements .-> PORT
    INF --> O[Ollama HTTP API]
    O --> M[Local model]
    API -. composition root wires implementations .-> INF
    API -. composition root wires implementations .-> DIS
```

Runtime calls flow from the use case through the injected implementation to Ollama. Compile-time dependencies point inward: Infrastructure depends on Application contracts; Application does not depend on Infrastructure or Ollama SDK types. API is the composition root. Domain remains unchanged.

## 4. Design questions and decisions

### 4.1 Responsibility
The Assistant owns question validation, orchestration of inference, and interpretation of provider-independent outcomes. It offers technical guidance, not authoritative product prices, stock availability or order status. Existing modules remain the source of business truth. It must not directly modify business data. Later tools must use existing application use cases and authorization rules.

### 4.2 Abstraction ownership
Define an application-owned port (provisional name `IAiAssistantService`) with an asynchronous answer operation accepting a provider-neutral request and cancellation token. The use case depends on this port. Do not expose HTTP response types, Ollama messages, SDK types or raw provider errors. One focused interface is sufficient; a generic AI framework or factory hierarchy is unnecessary.

### 4.3 Provider implementation
Place the Ollama adapter in Infrastructure. It maps the request to `/api/chat`, invokes the provider, validates the response and maps the result back to application semantics. Use an appropriately managed HTTP client or course-selected SDK; the exact SDK and version will be verified at implementation time. Provider-specific serialization, timeout configuration and thinking settings belong here. API registers the selected implementation through DI.

### 4.4 Domain modelling
No aggregate, entity, repository or migration is justified: the initial use case has no persistent identity, lifecycle or business invariants requiring a domain model. Application contracts are sufficient. Reconsider persistence only when conversation history or audit requirements are introduced.

### 4.5 Request contract
The public request contains one required `question` string. Do not accept provider name, model, temperature, system prompt or arbitrary tool definitions from the client. The application constructs the internal inference request. Request cancellation is propagated separately, not serialized. Existing authentication and authorization conventions apply; no new access policy is assumed.

### 4.6 Response contract
The public success response contains `answer` (non-empty string). Internally, the provider-neutral result distinguishes completed, truncated, unavailable, timeout and invalid-output outcomes. Optional operational metadata such as duration and token counts can be recorded internally when available; do not require every provider to report identical metrics. Do not expose raw reasoning, provider payloads or stack traces. Use existing ProblemDetails conventions for failures. A success response means generation completed with usable content, not that every factual claim has been independently verified.

### 4.7 Validation
Require a non-null, non-whitespace question; trim outer whitespace and preserve meaningful internal formatting. Start with a provisional maximum of 2000 characters and enforce it consistently in Application validation. Characters are not tokens: this is an input-size guard, not a guarantee that the complete prompt fits the context. Reserve space for system instructions and generated output; revisit token-aware budgeting when longer prompts and history are introduced. Reject invalid input before invoking the provider. Do not rely on client-side validation alone.

### 4.8 Configuration
Use strongly typed options, bound through existing configuration conventions. Proposed settings: Enabled, Provider, Ollama BaseUrl, Model, ContextLength, Temperature, MaxOutputTokens, Think and RequestTimeout. Initial timeout proposal: 90 seconds, allowing approximately 47 seconds for 2048 tokens at measured throughput plus overhead; not a service-level guarantee. Validate enabled-provider settings at startup; do not require unused provider settings when disabled. Do not expose configuration through the public request. Keep provider secrets out of source control when OpenAI is introduced. Host and container base URLs must be environment-specific.

### 4.9 Disabled behaviour
Register a disabled implementation when Enabled is false. Keep the endpoint contract stable; valid requests return a typed disabled outcome mapped to HTTP 503 with a safe ProblemDetails response. No network request is made. The rest of the application starts and operates normally. The UI may present an unavailable state; hiding UI controls alone is not enforcement. Avoid scattered configuration checks and avoid making Ollama a startup dependency.

### 4.10 Failure handling

| Condition | Application outcome | Proposed HTTP mapping |
|---|---|---|
| Invalid question | Validation failure | 400 |
| AI disabled | Disabled | 503 |
| Provider unreachable or temporarily unavailable | Unavailable | 503 |
| Provider request exceeds configured timeout | Timeout | 504 |
| Malformed response, missing or whitespace-only answer | Invalid provider output | 502 |
| Output limit reached | Truncated generation | 502 |
| Normal completion with non-empty answer | Success | 200 |
| Client cancellation | Cancel operation | No response guaranteed |

Mappings are proposed and should be reconciled with the existing global exception handler. Do not return empty success responses or silently replace failures with invented advice. Treat truncation as failure in this first release rather than present an incomplete answer as complete. A future streaming contract may explicitly represent partial output. Avoid automatic generation retries initially: they increase latency and resource consumption. Log failure category, elapsed time and correlation identifier; avoid logging raw prompts, reasoning or answers by default.

### 4.11 OpenAI extensibility
Add an OpenAI Infrastructure adapter implementing the same application port and map its completion semantics to the same outcomes. Add provider-specific options and DI registration. The use case, public endpoint and React success contract should remain unchanged for equivalent capabilities. Domain and database remain unchanged. New capabilities such as streaming or tools may legitimately require contract evolution; provider independence does not imply all models behave identically.

### 4.12 Testing
Application unit tests use a fake or stub port with deterministic outcomes. Verify valid questions, invalid questions without provider calls, disabled outcomes, unavailable provider, timeout, invalid content, truncation and cancellation propagation. Infrastructure adapter tests use controlled HTTP responses or an SDK test seam to verify request mapping, reasoning exclusion and error translation. API integration tests replace the port in DI and verify status codes and ProblemDetails. Keep real Ollama smoke tests opt-in and assert structural properties, not exact generated wording. Existing CI should not require a downloaded model or GPU.

## 5. Architectural scenarios

| Scenario | Decision and rationale |
|---|---|
| A — Provider unavailable | Return 503 with a safe message. A fabricated fallback would conceal failure. Existing commerce functions continue. |
| B — AI disabled | Use disabled implementation; no provider call or startup dependency. Stable endpoint with explicit 503. |
| C — Truncated generation | Map length-limit completion to a typed failure, even if HTTP 200 and done=true. Do not expose partial output as a complete answer. |
| D — Provider replacement | Change Infrastructure adapter, options and composition root. Equivalent use case and UI contracts remain stable. |
| E — Browser closed | Propagate request-aborted cancellation through the use case and provider call. Dispose resources and do not retry. Cancellation of the local HTTP request does not guarantee immediate remote inference termination; verify provider behaviour later. |

## 6. Alternatives and trade-offs

| Alternative | Decision |
|---|---|
| Separate AI microservice | Defer: adds deployment and network complexity without a current scaling or isolation requirement. |
| Direct Ollama SDK dependency in Application | Reject: couples business orchestration to provider contracts. |
| Generic multi-provider capability registry | Defer: one active provider and one operation do not justify it. |
| Persist every conversation | Defer: adds privacy, retention and schema concerns without a requirement. |
| Non-thinking model | Revisit if latency becomes unacceptable; current model supports upcoming tool-calling learning objectives. |
| Manual reasoning-tag removal | Reject: brittle and unnecessary with the verified thinking-enabled response. |

## 7. Deployment considerations

Ollama runs natively on macOS to use Metal acceleration. Existing frontend, API and PostgreSQL containers remain unchanged at this design stage. When the API runs inside a container, localhost refers to that container, not macOS. A host gateway address such as host.docker.internal is a candidate, not a verified Rancher Desktop configuration. Verify routing and listener accessibility before modifying Compose. Do not expose the unauthenticated Ollama API broadly to the network. Keep core API health independent of optional AI availability.

## 8. Implementation sequence and acceptance criteria

1. Step 3.2: define assistant request/response contracts and validation.
2. Step 3.3: define application port and configuration boundaries.
3. Step 3.4: implement Ollama adapter.
4. Step 3.5: implement disabled behaviour and DI registration.
5. Step 3.6: expose API endpoint using existing conventions.
6. Step 3.7: integrate React assistant UI.
7. Step 3.8: verify container-to-host connectivity and deployment configuration.
8. Step 3.9: complete automated tests and opt-in live smoke test.

Acceptance: a valid question returns a non-empty answer without reasoning text; invalid input never invokes the provider; disabled or unavailable AI does not break existing modules; truncated responses are not presented as complete; cancellation propagates; automated tests run without Ollama; provider-specific types remain outside Application and Domain.

## 9. Review notes and unresolved decisions

This design is based on the established project architecture and observed inference experiments, not a fresh inspection of the current repository or original lesson-by-lesson syllabus. Exact namespaces, endpoint route, validation mechanism, SDK choice and exception mappings require verification against the codebase and course before implementation. The 2000-character limit, 90-second timeout, answer-only public response and truncation-as-failure policy are proposed engineering decisions requiring review. No source code, dependencies, database schema or deployment configuration has been changed.

## 10. References for implementation verification

- Ollama chat API: https://docs.ollama.com/api/chat
- Ollama thinking: https://docs.ollama.com/capabilities/thinking
- Ollama model information: https://docs.ollama.com/api/show
- Project-local evidence: model metadata, ollama ps and three HTTP inference experiments recorded in the Milestone 2 discussion.

External documentation links are provided for subsequent verification; they were not freshly checked for this design revision.
