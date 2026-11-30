import { fetchJson, streamSSE } from './client';
import { AGENT_API_ROUTES } from '../constants/agent';
import { API_ROUTES } from '../constants/apiRoutes';
import type { AdminChatRequest, AgentChatResult, AgentStreamEvent, ChatRequest } from '../types/agent';

/**
 * Gửi tin nhắn câu hỏi tới AI Agent và nhận phản hồi đồng bộ trọn gói.
 * @param request Payload câu hỏi và ngữ cảnh tour
 */
export async function sendChatMessageSync(request: ChatRequest): Promise<AgentChatResult> {
  return await fetchJson<AgentChatResult>(AGENT_API_ROUTES.CHAT, {
    method: 'POST',
    body: JSON.stringify(request),
  });
}

/**
 * Gửi câu lệnh điều hành tới AI Agent Commander (/admin) và nhận phản hồi đồng bộ.
 * @param request Payload câu lệnh điều hành và ngữ cảnh màn hình
 */
export async function sendAdminChatMessageSync(request: AdminChatRequest): Promise<AgentChatResult> {
  return await fetchJson<AgentChatResult>(AGENT_API_ROUTES.ADMIN_CHAT, {
    method: 'POST',
    body: JSON.stringify(request),
  });
}

/**
 * Truyền phát câu hỏi tới AI Agent và nhận sự kiện thời gian thực qua Server-Sent Events (SSE).
 * Không có fallback mô phỏng: mọi lỗi kết nối/HTTP được ném ra để UI hiển thị thông báo lỗi thật.
 * @param request Payload câu hỏi
 * @param onEvent Hàm callback nhận các sự kiện: tool_start, tool_end, token, completed
 * @param signal AbortSignal để hủy request khi người dùng muốn dừng
 */
export async function streamChatMessage(
  request: ChatRequest,
  onEvent: (event: AgentStreamEvent) => void,
  signal?: AbortSignal
): Promise<void> {
  await streamSSE<AgentStreamEvent>(AGENT_API_ROUTES.CHAT_STREAM, request, onEvent, signal);
}

/**
 * Thông tin LLM đang được cấu hình tại /admin/settings/llm (rút gọn cho hiển thị).
 */
export interface ActiveLlmInfo {
  driver: string;
  model: string;
  isConfigured: boolean;
}

/**
 * Lấy driver và model LLM đang cấu hình từ backend (GET /llm-setting).
 * Ném lỗi nếu backend không phản hồi để UI tự quyết định cách hiển thị.
 */
export async function getActiveLlmInfo(): Promise<ActiveLlmInfo> {
  const json = await fetchJson<{ success: boolean; data?: ActiveLlmInfo }>(API_ROUTES.ADMIN.LLM_SETTINGS.BASE);
  if (!json.success || !json.data) {
    throw new Error('Không đọc được cấu hình LLM từ máy chủ.');
  }
  return {
    driver: json.data.driver,
    model: json.data.model,
    isConfigured: json.data.isConfigured,
  };
}
