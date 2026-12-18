# TechAdvisor AI — Product Charter

**Version:** 1.0  
**Author:** Karthick Jayakumar  
**Status:** Draft  
**Tagline:** Discover. Compare. Decide.

## 1. Product Overview

TechAdvisor-AI is an intelligent electronics commerce platform. It also provides technical support for customers. Customers can search, filter and compare products. Customers can add the products to cart and make order

## 2. Problem Statement

### Current situation

Customers usually use so many online platforms to buy electronic products. Customers feel lack of product information and unaware of other products which they may feel better later. 

### Problems

- No in-built comparison capability
- No clear information about product
- No guidance or suggestions to the customers to choose what is best for them 

### Impact

Customers who buys product online does not feel delighted after the product use. They feel like they chose wrong product so they either return the product or keep it unused. Some products they chose are not last longing meeting their usage

## 3. Product Vision

Customers should be confident enough before making the order. They should not be doubtful after making the order

## 4. Product Mission

TechAdvisor-AI will help customers with all information they must know before making the order. TechAdvisor assists the customers to be aware of competitive products and also understand the customer needs and recommend the products which fulfill the customer requirements

## 5. Stakeholders

| Stakeholder      | Role                                   | Needs                                                                       |
|------------------|----------------------------------------|-----------------------------------------------------------------------------|
| Shopper          | End user                               | Reliable product information and persnoalized shopping assitance            |
| Administrator    | Product and knowledge management       | Efficient way to maintain product, inventory and knowledge information      |
| Developer        | Software development and maintenance   | Develop the frontend and backend application                                |
| Product owner    | Product direction and scope management | Decides the features, behavior of application                               |

## 6. Product Objectives

### Business objectives

- Simplify electronics product discovery through search, filtering and intelligent shopping assistance.
- Help customers identify products that meet their requirements, preferences and budget.
- Provide reliable and evidence-grounded technical information and product support.
- Reduce customer uncertainty and unnecessary research effort during purchasing decisions.
- Provide a unified experience for product discovery, technical assistance, cart management and simulated purchasing.
- Maintain customer control over sensitive actions and purchasing decisions.

### Engineering and learning objectives

- Refresh and strengthen advanced C#, .NET and full-stack software development skills through independent implementation.

- Develop architectural expertise by designing a maintainable, modular and extensible enterprise application.

- Gain practical experience with Clean Architecture, dependency inversion, domain modelling and application design patterns.

- Develop expertise in generative AI, LLM integration, function calling, RAG, MCP and agentic AI systems.

- Understand single-agent and multi-agent orchestration, agent governance, durable memory and human-in-the-loop workflows.

- Strengthen production engineering skills through automated testing, security, observability, troubleshooting and evaluation.

- Gain practical experience with containerization, Azure AI Foundry, Azure managed services and Azure Kubernetes Service.

- Build an independently developed engineering portfolio demonstrating architectural reasoning, implementation quality and technical decision-making.

## 7. Product Scope

### V1 — Course-aligned release

The initial release will closely follow the capabilities and implementation sequence of the NexaStore reference application from the Agentic AI course.

#### Electronics commerce

- Product catalogue and category management.

- Product search, filtering and technical specifications.

- Inventory and availability management.

- Product details and pricing.

- Shopping cart management.

- Simulated checkout and order management.

- Basic administration of products, inventory and knowledge documents.

#### AI assistant

- Conversational shopping and technical support assistant.

- Local LLM integration using Ollama.

- Cloud LLM integration using OpenAI.

- Provider-independent AI integration.

- Prompt management and streaming responses.

- Function calling and controlled application tools.

- Conversational product comparisons using available product information and retrieved evidence.

#### Knowledge and retrieval

- PDF document ingestion and text extraction.

- Document chunking and embedding generation.

- PostgreSQL and pgvector-based vector retrieval.

- Retrieval-Augmented Generation.

- Hybrid search, relevance scoring and source citations.

- Evidence-grounded responses and insufficient-evidence handling.

#### Agentic AI

- Model Context Protocol integration.

- MCP tools, resources and discovery.

- Single-agent architecture.

- JEV-based agent governance.

- Production agent harness.

- Multi-agent orchestration.

- Durable agent memory and execution state.

- Human-in-the-loop approval workflows.

- Agentic UI and activity visualization.

#### Production engineering and deployment

- Authentication and authorization.

- Prompt security and agent guardrails.

- Automated testing and AI evaluation.

- Structured logging, telemetry and observability.

- Docker-based local development and deployment.

- GitHub-based source control and CI/CD.

- Azure AI Foundry integration.

- Azure managed services.

- Azure Kubernetes Service deployment exercise.

### V2 — Original product enhancements

The following capabilities will be considered after completing and reviewing the course-aligned V1 release.

- Dedicated side-by-side product comparison interface.

- Weighted product ranking based on customer preferences.

- Advanced personalized recommendation capabilities.

- PC component compatibility validation.

- Budget-based product and configuration optimization.

- Advanced technical troubleshooting workflows.

- Specialized comparison and compatibility agents.

- AI evaluation and performance dashboard.

### V3 - Future experiments

- Potential future capabilities include:

- Multimodal product discovery.

- Authorized external retailer integrations.

- Product price tracking.

- Machine learning-based recommendation systems.

- Advanced retrieval and LLMOps capabilities.

- These capabilities are exploratory and require separate approval before implementation.

### Out of scope

- Real payment processing and financial transactions.

- Real order fulfilment and logistics management.

- Unauthorized external retailer scraping.

- Native Android and iOS applications during V1.

- Training proprietary large language models from scratch.

- Use of real customer data or proprietary employer information.

- Unapproved technologies and infrastructure outside the course-aligned scope.

## 8. Constraints and Principles

Refer to the TechAdvisor AI Product and Technical Blueprint v1.0 for approved architectural, technical, business, security and development constraints.

## 9. Success Criteria

Refer to the functional requirements, acceptance criteria and milestone completion gates defined in the TechAdvisor AI Product and Technical Blueprint v1.0.

## References

- TechAdvisor AI Product and Technical Blueprint v1.0
- Agentic AI course syllabus
- Agentic AI course description
