import type { ApiResult } from "@/lib/http/types";

const CART_ERROR_MESSAGES: Record<string, string> = {
  INSUFFICIENT_STOCK: "Недостатньо товару на складі для вибраної кількості.",
  UNAUTHORIZED: "Увійдіть у свій акаунт, щоб керувати кошиком.",
  RESOURCE_NOT_FOUND: "Товар або позицію кошика не знайдено.",
  VALIDATION_ERROR: "Некоректна кількість товару (дозволено від 1 до 99).",
  NETWORK_ERROR: "Сервер тимчасово недоступний. Спробуйте ще раз.",
};

/** Maps RFC 7807 API error codes to actionable Ukrainian cart messages. */
export function resolveCartErrorMessage(result: Pick<ApiResult<unknown>, "errorCode" | "error">): string {
  if (result.errorCode && CART_ERROR_MESSAGES[result.errorCode]) {
    return CART_ERROR_MESSAGES[result.errorCode];
  }
  return result.error ?? "Не вдалося оновити кошик. Спробуйте ще раз.";
}

/** Standard client-side guard response when a cart mutation is attempted without a session. */
export function createUnauthorizedCartResult<T>(): ApiResult<T> {
  return {
    data: null,
    error: CART_ERROR_MESSAGES.UNAUTHORIZED,
    errorCode: "UNAUTHORIZED",
    status: 401,
    cacheStatus: null,
    retryAfter: null,
    fieldErrors: null,
  };
}
