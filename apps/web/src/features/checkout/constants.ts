import type { PaymentMethodOption } from "./types";

export const PAYMENT_METHOD_OPTIONS: readonly PaymentMethodOption[] = [
  {
    value: "card",
    label: "Банківська картка",
    description: "Миттєва оплата через захищений платіжний шлюз.",
  },
  {
    value: "bank_transfer",
    label: "Безготівковий розрахунок",
    description: "Рахунок-фактура PDF для юридичних осіб та ФОП.",
  },
  {
    value: "cod",
    label: "Післяплата при отриманні",
    description: "Оплата готівкою або карткою у відділенні перевізника.",
  },
];
