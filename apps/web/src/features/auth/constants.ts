export const AUTH_ROUTES = {
  login: "/login",
  register: "/register",
  home: "/",
  orders: "/account/orders",
  admin: "/admin",
} as const;

export const EMAIL_DOMAIN_REGEX = /^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$/;

export const PASSWORD_RULES = [
  { id: "min-length", label: "Мінімум 8 символів", test: (v: string) => v.length >= 8 },
  { id: "uppercase", label: "Одна велика літера (A–Z)", test: (v: string) => /[A-Z]/.test(v) },
  { id: "lowercase", label: "Одна мала літера (a–z)", test: (v: string) => /[a-z]/.test(v) },
  { id: "digit", label: "Одна цифра (0–9)", test: (v: string) => /[0-9]/.test(v) },
  {
    id: "special",
    label: "Один спеціальний символ (!@#$…)",
    test: (v: string) => /[^a-zA-Z0-9]/.test(v),
  },
] as const;

export const AUTH_ERROR_MESSAGES: Record<string, string> = {
  UNAUTHORIZED: "Невірний email або пароль.",
  CONFLICT: "Акаунт із таким email уже існує.",
  VALIDATION_ERROR: "Перевірте правильність заповнення полів.",
  RATE_LIMIT_EXCEEDED: "Забагато спроб входу. Спробуйте трохи пізніше.",
  REFRESH_TOKEN_REUSED: "Сесію завершено з міркувань безпеки. Увійдіть знову.",
  NETWORK_ERROR: "Не вдалося з’єднатися із сервером. Спробуйте ще раз.",
};
