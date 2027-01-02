import type { AskAssistantRequest, AskAssistantResponse } from '../../shared/contracts';
import { request } from '../../shared/http';
import { askAssistantRequestSchema, askAssistantResponseSchema } from '../../shared/contracts';

export function askAssistant(body: AskAssistantRequest, signal?: AbortSignal): Promise<AskAssistantResponse> {
  return request('/api/assistant/ask', askAssistantResponseSchema, { method: 'POST', body: askAssistantRequestSchema.parse(body), signal, timeoutMs: 130_000 });
}