import type { ApiResult } from "@/lib/http/types";

const CHECKOUT_ERROR_MESSAGES: Record<string, string> = {
  INSUFFICIENT_STOCK: "Недостатньо товару на складі. Оновіть кошик і спробуйте знову.",
  PAYMENT_FAILED: "Платіжний шлюз відхилив або не обробив оплату. Кошик збережено — спробуйте ще раз.",
  IDEMPOTENCY_KEY_MISSING: "Відсутній ключ ідемпотентності. Оновіть сторінку та повторіть спробу.",
  IDEMPOTENCY_PAYLOAD_MISMATCH: "Дані замовлення змінено після попередньої спроби. Повторіть відправлення.",
  EMPTY_CART: "Ваш кошик порожній. Додайте товари перед оформленням.",
  UNAUTHORIZED: "Сесія завершилася. Увійдіть повторно, щоб оформити замовлення.",
  NETWORK_ERROR: "Сервер тимчасово недоступний. Кошик збережено — повторіть спробу.",
};

/** Maps RFC 7807 checkout error codes to actionable Ukrainian messages. */
export function resolveCheckoutErrorMessage(
  result: Pick<ApiResult<unknown>, "errorCode" | "error">,
): string {
  if (result.errorCode && CHECKOUT_ERROR_MESSAGES[result.errorCode]) {
    return CHECKOUT_ERROR_MESSAGES[result.errorCode];
  }
  return result.error ?? "Не вдалося оформити замовлення. Кошик збережено.";
}
