# TORQ — Precision Tools & Workshop Equipment Commerce Platform

> **Технічне завдання** на розробку e-commerce платформи  
> **Версія:** 1.0 — Production & Quality Engineering Baseline  
> **Статус:** нормативна специфікація для реалізації Committed v1 та повного циклу Quality Engineering  
> **Ціль:** швидкий, відмовостійкий production-ready інтернет-магазин професійних інструментів та обладнання із вбудованою багаторівневою системою забезпечення якості (Full-Spectrum QA / SDET)  
> **Primary users:** Customer (покупець), Store Admin / Catalog Manager  
> **Технологічний стек:** Next.js (React, TypeScript) · .NET 9 (Clean Architecture) · PostgreSQL 16 · Redis 7 · Docker · Playwright · Testcontainers · k6 · Lighthouse CI · OWASP ZAP  
> **Мова документа:** українська; назви API, сутностей, полів і технологій — англійською  

---

## Зміст

1. [Загальні положення](#1-загальні-положення)
2. [Продуктова модель, межі системи та Committed v1 Scope](#2-продуктова-модель-межі-системи-та-committed-v1-scope)
3. [Користувачі, ролі та модель авторизації](#3-користувачі-ролі-та-модель-авторизації)
4. [Каталог, пошук та стратегія кешування Redis](#4-каталог-пошук-та-стратегія-кешування-redis)
5. [Картка товару, SSR та SEO-архітектура](#5-картка-товару-ssr-та-seo-архітектура)
6. [Кошик, резервування залишків, Checkout та PDF-інвойси](#6-кошик-резервування-залишків-checkout-та-pdf-інвойси)
7. [Транзакційні сповіщення та Email-підсистема](#7-транзакційні-сповіщення-та-email-підсистема)
8. [Адміністрування каталогу та замовлень](#8-адміністрування-каталогу-та-замовлень)
9. [Accessibility (WCAG 2.2 AA) та UX-стандарти](#9-accessibility-wcag-22-aa-та-ux-стандарти)
10. [Технічна архітектура](#10-технічна-архітектура)
11. [Модель даних та структура кешу](#11-модель-даних-та-структура-кешу)
12. [REST API, контракти та обробка помилок](#12-rest-api-контракти-та-обробка-помилок)
13. [Безпека, захист даних та OWASP Compliance](#13-безпека-захист-даних-та-owasp-compliance)
14. [Нефункціональні вимоги, продуктивність та надійність](#14-нефункціональні-вимоги-продуктивність-та-надійність)
15. [Observability та технічна діагностика](#15-observability-та-технічна-діагностика)
16. [Quality Engineering та багаторівнева архітектура тестування](#16-quality-engineering-та-багаторівнева-архітектура-тестування)
17. [CI/CD Quality Gates та звітність](#17-cicd-quality-gates-та-звітність)
18. [QA-артефакти та управління дефектами](#18-qa-артефакти-та-управління-дефектами)
19. [Roadmap реалізації та критерії готовності релізів](#19-roadmap-реалізації-та-критерії-готовності-релізів)
20. [Додатки](#20-додатки)

---

## 1. Загальні положення

### 1.1. Мета продукту

**TORQ** — спеціалізована e-commerce платформа для продажу професійного ручного, електричного та вимірювального інструменту, оснастки й обладнання для майстерень.

Система проєктується як реальний комерційний веб-продукт із акцентом на:

* **миттєвий Server-Side Rendered (SSR) каталог** із високим індексуванням у пошукових системах;
* **високу пропускну здатність читання** завдяки кешуванню каталогу в Redis з атомарною інвалідацією при зміні цін або залишків;
* **фінансову та складську консистентність** при оформленні замовлень (транзакційне списання залишків у PostgreSQL, захист від overselling та подвійного списання через `Idempotency-Key`);
* **доступність інтерфейсу** за стандартом WCAG 2.2 AA;
* **вбудовану інженерну якість (Quality Built-In)** — кожна бізнес-вимога, архітектурний інваріант і нефункціональний поріг покриті автоматизованими перевірками на всіх рівнях тестової піраміди.

### 1.2. Позиціонування

> **TORQ — Precision Tools & Workshop Equipment Commerce Platform.**

Український варіант:

> **TORQ — високопродуктивна e-commerce платформа професійних інструментів із гарантованою точністю залишків, прозорим оформленням замовлень та перевіреною якістю на кожному релізі.**

### 1.3. Основні інженерні та продуктові принципи

1. **Correctness over Feature Bloat.** Мінімальний, але бездоганно реалізований e-commerce скоуп без «напівробочих» екранів.
2. **Database as Source of Truth.** Авторитетним джерелом цін, залишків і замовлень є PostgreSQL; Redis є лише прискорювачем читання та розподіленим шаром захисту.
3. **Zero Overselling.** Два одночасних запити на останню одиницю товару ніколи не можуть призвести до від'ємного залишку на складі.
4. **Idempotent Money Flows.** Повторна відправка запиту чекауту (подвійний клік, мережевий ретрай) із тим самим `Idempotency-Key` повертає результат першої операції без дублювання замовлення.
5. **SEO-First Storefront.** Публічні сторінки рендеряться на сервері (Next.js SSR), мають семантичну розмітку та структуровані дані JSON-LD до виконання клієнтського JS.
6. **Security by Design.** Усі критичні мутації перевіряють автентифікацію, роль і володіння ресурсом на сервері; клієнтські ціни ніколи не використовуються для розрахунку суми замовлення.
7. **Accessibility by Default.** Доступність (WCAG 2.2 AA) є базовою вимогою UI-компонентів, а не додатковим режимом.
8. **Deterministic Quality Verification.** Усі тести виконуються в ізольованому Docker-середовищі з відтворюваним станом БД та кешу; 0% залежності від сторонніх нестабільних серверів.
9. **Graceful Degradation.** Тимчасова недоступність Redis або SMTP-сервера не ламає перегляд каталогу та оформлення замовлення.

### 1.4. Ключові бізнес-проблеми, які вирішує архітектура TORQ

| Проблема типових e-commerce систем | Архітектурне рішення TORQ |
| --- | --- |
| Застарілі ціни в каталозі після оновлення адміном | Явна інвалідація ключів Redis (versioned cache namespace) під час транзакції оновлення товару |
| Подвійні замовлення при нестабільному інтернеті | Обов'язковий `Idempotency-Key` + таблиця `idempotency_records` + Distributed Lock у Redis |
| Продаж неіснуючого залишку при піковому навантаженні | Атомарне умовне оновлення (`WHERE stock_quantity >= @qty`) + Optimistic Concurrency (`version`) у PostgreSQL |
| Повільне завантаження сторінок і погана індексація SPA | Next.js App Router SSR + JSON-LD `Product` schema + автоматичний аудит SEO та Core Web Vitals |
| Витік чужих замовлень та інвойсів (IDOR / BOLA) | Resource Ownership Policy на рівні Application Layer + автотести безпеки OWASP API Top 10 |
| Регресії інтерфейсу після оновлень верстки | Автоматична візуальна регресія (Playwright snapshots у Linux Docker) + axe-core аудит |

---

## 2. Продуктова модель, межі системи та Committed v1 Scope

### 2.1. Функціональні модулі платформи

TORQ складається із семи чітко ізольованих доменних модулів:

1. **Identity & Access** — реєстрація, автентифікація, JWT + Refresh Token Rotation, RBAC.
2. **Catalog & Search** — категорії, бренди, товари, фільтрація, сортування, пагінація, Redis-кешування.
3. **Cart** — керування кошиком, серверний перерахунок підсумків, перевірка доступності залишків.
4. **Checkout & Orders** — оформлення замовлень, ідемпотентність, резервування складу, платіжний шлюз (адаптер), історія замовлень.
5. **Invoicing** — генерація та захищене завантаження PDF-інвойсів.
6. **Notifications** — транзакційні листи підтвердження замовлення через Transactional Outbox + SMTP (Mailpit у dev/QA).
7. **Admin Backoffice** — керування цінами, залишками, статусами товарів і замовлень із журналом аудиту.

### 2.2. Розділення Committed v1 та Vision Roadmap

Щоб забезпечити високу інженерну якість без розтягування розробки на місяці, система чітко розділяє **Committed v1** (реалізується за 7–10 днів із 100% QA-покриттям) та **Vision Roadmap**.

#### Committed v1 Scope (Обов'язковий реліз)

* SSR-вітрина каталогу з пошуком, фільтрами за категорією, брендом, діапазоном цін, сортуванням і пагінацією.
* Детальна сторінка товару з динамічним SEO, JSON-LD, залишком на складі та галереєю.
* Реєстрація, логін, логаут, ротація refresh-токенів, ролі `Customer` та `Admin`.
* Серверний кошик + повний Checkout із `Idempotency-Key`, списанням залишку в PostgreSQL, симуляцією платіжного шлюзу (Payment Adapter) та генерацією PDF-інвойсу.
* Особистий кабінет покупця: історія замовлень, деталі замовлення, скачування PDF-інвойсу.
* Адмін-панель (API + мінімальний UI): створення/редагування товару, зміна ціни та залишку з інвалідацією Redis, зміна статусу замовлення.
* Відправка email-підтвердження замовлення через Outbox у Mailpit.
* **Повний QA-контур (9 рівнів тестування)** + Docker-стенд + GitHub Actions CI/CD + Allure Report на GitHub Pages + `/docs` артефакти.

#### Vision Roadmap (Поза межами v1)

* Підключення реального платіжного провайдера (Stripe / LiqPay) через існуючий `IPaymentGateway`.
* Промокоди, програми лояльності та багаторівневі B2B-прайси.
* Відгуки покупців та рейтинги з модерацією.
* Повнотекстовий пошук через Elasticsearch / Meilisearch.
* Мультивалютність та інтеграція зі службами доставки (Нова Пошта / DHL).

### 2.3. Що TORQ навмисно не робить у v1

* Не зберігає сирі дані банківських карток (PCI-DSS scope винесено в адаптер платіжного шлюзу).
* Не дозволяє клієнту передавати ціну товару або суму знижки у запиті чекауту.
* Не використовує локальний `localStorage` як єдине джерело істини для авторизованого кошика чи замовлень.
* Не експонує тестовий скидач БД (`/api/v1/testing/reset`) у `Production` середовищі.

---

## 3. Користувачі, ролі та модель авторизації

### 3.1. Ролі системи

| Роль | Код | Опис та межі доступу |
| --- | --- | --- |
| **Guest** | `anonymous` | Перегляд каталогу, пошук, фільтри, сторінка товару, `robots.txt`/`sitemap.xml`, реєстрація, логін. |
| **Customer** | `customer` | Усі права Guest + керування власним кошиком, оформлення замовлень, перегляд **виключно власних** замовлень і PDF-інвойсів, оновлення власного профілю. |
| **Admin** | `admin` | Усі права Customer + CRUD товарів, категорій, брендів, оновлення цін і залишків, перегляд усіх замовлень, зміна статусів замовлень, перегляд Audit Log. |

### 3.2. Модель автентифікації

* **Access Token:** короткоживучий JWT (TTL: `15 хвилин`), підписаний алгоритмом `HS256` або `RS256`, містить claims: `sub` (UserId), `email`, `role`, `jti`, `iat`, `exp`.
* **Refresh Token:** криптографічно випадковий непрозорий токен (TTL: `7 днів`), зберігається в PostgreSQL у вигляді SHA-256 хешу (`refresh_tokens`), передається у `HttpOnly; Secure; SameSite=Lax` cookie (для Web) або у тілі відповіді для API-клієнтів за конфігурацією.
* **Refresh Token Rotation & Reuse Detection:** кожне оновлення інвалідує попередній refresh-токен і видає новий. Повторне використання вже витраченого токена негайно відкликає всю сім'ю токенів (`token_family_id`) користувача.
* **Хешування паролів:** `Argon2id` або `BCrypt` (work factor ≥ 11).

### 3.3. Інваріанти авторизації (Effective Authorization)

Кожна захищена операція перевіряється в Application Layer за формулою:

```text
Authorized =
    ValidActiveToken
    AND RoleAllowed(user.role, operation)
    AND ResourceOwnershipSatisfied(user.id, resource.owner_id, user.role)
```

**Обов'язкові інваріанти безпеки:**

1. `Customer A` при спробі виконати `GET /api/v1/orders/{orderId_of_B}` або `GET /api/v1/orders/{orderId_of_B}/invoice` отримує `403 Forbidden` (або `404 Not Found` за anti-enumeration політикою — стандартно для v1 фіксуємо `403 Forbidden` із RFC 7807 Problem Details без розкриття деталей замовлення).
2. `Customer` при спробі викликати будь-який `/api/v1/admin/*` ендпоінт отримує `403 Forbidden`.
3. Неавторизований запит на захищений ендпоінт завжди повертає `401 Unauthorized`.
4. Приховання кнопки у Next.js UI ніколи не вважається захистом — сервер завжди виконує повторну перевірку прав.

---

## 4. Каталог, пошук та стратегія кешування Redis

### 4.1. Функціональність каталогу

Публічний каталог підтримує:

* **Пошук (`q`):** регістронезалежний пошук по `name`, `sku`, `short_description` (параметризовані запити EF Core `ILike`, захищені від SQL-ін'єкцій).
* **Фільтри:**
  * `categorySlug` (одна або кілька категорій);
  * `brandSlug` (один або кілька брендів);
  * `minPrice`, `maxPrice` (валідація `minPrice <= maxPrice`, `>= 0`);
  * `inStockOnly` (`true | false`).

* **Сортування (`sort`):** `price_asc`, `price_desc`, `newest`, `name_asc`.
* **Пагінація:** `page` (default `1`), `pageSize` (default `12`, hard max `48`).

### 4.2. Архітектура кешування в Redis (Cache-Aside + Namespace Versioning)

Каталог — найбільш навантажений read-path платформи. Для зменшення навантаження на PostgreSQL використовується дворівнева стратегія в Redis:

#### Ключі та TTL

| Сутність | Формат ключа в Redis | TTL | Призначення |
| --- | --- | --- | --- |
| Поточна версія каталогу | `torq:catalog:version` | Без TTL (persisted counter) | Миттєва O(1) інвалідація всіх списків фільтрації без `KEYS *` |
| Список каталогу | `torq:catalog:v{ver}:list:{sha256(normalized_query)}` | `300 с` (5 хв) | Кешування результатів пошуку/фільтрів/пагінації |
| Картка товару | `torq:product:slug:{slug}` | `600 с` (10 хв) | Швидкий SSR-рендер сторінки товару |
| Довідники (категорії/бренди) | `torq:catalog:facets:v{ver}` | `900 с` (15 хв) | Фільтри сайдбару |

#### Діагностичний заголовок `X-Cache`

Усі кешовані `GET`-ендпоінти каталогу повертають HTTP-заголовок:

* `X-Cache: MISS` — дані отримано з PostgreSQL і записано в Redis.
* `X-Cache: HIT` — дані віддано напряму з Redis без звернення до PostgreSQL.
* `X-Cache: BYPASS` — Redis тимчасово недоступний (graceful degradation) або передано адміністративний bypass.

#### Правило інвалідації кешу (Cache Invalidation Invariant)

Кеш **зобов'язаний** інвалідуватися при будь-якій із подій:

1. Адмін створює, оновлює (ціна, назва, залишок, активність) або архівує товар.
2. Успішний Checkout змінює `stock_quantity` товарів у замовленні.

**Механізм:** після коміту транзакції в PostgreSQL виконується:

* `INCR torq:catalog:version` (миттєво робить усі старі списки недійсними);
* `DEL torq:product:slug:{slug}` для кожного зміненого товару.

#### Fallback при падінні Redis

Якщо Redis недоступний або перевищив timeout (`150 ms`):

* запит не падає з `500`;
* система логує warning із `event=redis_cache_bypass`, виконує запит до PostgreSQL і повертає `200 OK` із заголовком `X-Cache: BYPASS`.

---

## 5. Картка товару, SSR та SEO-архітектура

### 5.1. Next.js SSR-вимоги

Публічні маршрути (`/`, `/catalog`, `/products/[slug]`) рендеряться на сервері через **Next.js App Router (Server Components)**:

* початкова HTML-відповідь від сервера (до виконання клієнтського JavaScript) **обов'язково містить**: назву товару/каталогу, ціну, опис, статус наявності та ключові посилання;
* заборонено рендерити основний контент картки товару лише після клієнтського `useEffect` із порожнім скелетоном для пошукових ботів.

### 5.2. Обов'язкові SEO-елементи

| Елемент | Вимога |
| --- | --- |
| `<html lang="uk">` | Обов'язковий коректний атрибут мови документа |
| `<title>` | Унікальний для кожної сторінки, довжина `30–65` символів (напр., `Bosch GSR 18V-50 — Дриль-шуруповерт | TORQ`) |
| `<meta name="description">` | Унікальний, непорожній, довжина `70–160` символів |
| `<link rel="canonical">` | Коректний абсолютний URL сторінки без зайвих tracking-параметрів |
| OpenGraph | `og:title`, `og:description`, `og:type`, `og:url`, `og:image` на всіх публічних сторінках |
| Заголовки | Рівно один `<h1>` на сторінці; ієрархія `h1 → h2 → h3` без пропусків |
| JSON-LD (`Product`) | На сторінці `/products/[slug]` валідний `<script type="application/ld+json">` зі схемою ``https://schema.org/Product`` (`name`, `sku`, `image`, `description`, `brand`, `offers.price`, `offers.priceCurrency`, `offers.availability`) |
| Зображення | 100% зображень мають змістовний атрибут `alt` (не порожній для продуктових фото), `naturalWidth > 0`, коректні `width`/`height` для запобігання CLS |
| Технічні файли | `/robots.txt` (блокує індексацію `/admin`, `/checkout`, `/account`, `/api`) та динамічний `/sitemap.xml` з усіма активними товарами і категоріями |
| Биті посилання | 0 внутрішніх посилань на публічних сторінках, що повертають `404` або `500` |

---

## 6. Кошик, резервування залишків, Checkout та PDF-інвойси

### 6.1. Кошик (`Cart`)

* Для авторизованого користувача кошик зберігається у PostgreSQL (`carts`, `cart_items`).
* Підтримувані операції: додавання товару, зміна кількості, видалення позиції, очищення кошика.
* **Валідація залишку:** не можна додати в кошик кількість, більшу за `product.stock_quantity`, або товар зі статусом `is_active = false` (`409 Conflict`, `code = INSUFFICIENT_STOCK`).
* **Серверний розрахунок сум:** `subtotal`, `taxAmount` (фіксована ставка ПДВ `20%` або конфігурована ставка), `shippingAmount` (`0` при сумі ≥ `5000 UAH`, інакше `150 UAH`), `totalAmount` обчислюються **виключно на бекенді** у типі `decimal(18,2)` із банківським/стандартним округленням `MidpointRounding.AwayFromZero`.

### 6.2. Checkout та фінансові інваріанти

#### Потік оформлення замовлення

```text
Client (POST /api/v1/orders + Header: Idempotency-Key)
  ↓
1. Валідація DTO (адреса доставки, метод оплати) + перевірка Idempotency-Key
  ↓
2. Якщо ключ уже існує:
   - той самий payload hash → повернути збережену відповідь (200/201) без повторного списання
   - інший payload hash → 422 Unprocessable Entity (IDEMPOTENCY_PAYLOAD_MISMATCH)
  ↓
3. Старт DB Transaction (ReadCommitted + атомарний умовний UPDATE складу):
   - перевірка кошика (не порожній)
   - блокування та списання залишків:
     UPDATE products SET stock_quantity = stock_quantity - @qty, version = version + 1
     WHERE id = @id AND stock_quantity >= @qty AND is_active = true
   - якщо affected_rows == 0 → Rollback + 409 Conflict (INSUFFICIENT_STOCK)
  ↓
4. Виклик IPaymentGateway.ChargeAsync(orderRef, totalAmount, paymentMethod)
   - при відмові/таймауті шлюзу → Rollback транзакції (залишок НЕ списується, кошик НЕ очищається)
   - повернення 502 Bad Gateway або 402 Payment Required із зрозумілим Problem Details
  ↓
5. Збереження Order + OrderItems (snapshot ціни й назви на момент покупки)
   + запис у idempotency_records
   + запис події OrderConfirmed у outbox_messages
   + очищення кошика
   + Commit Transaction
  ↓
6. Інвалідація Redis-кешу каталогу та змінених товарів
  ↓
7. Відповідь 201 Created (orderNumber, status, totals, invoiceUrl)
```

#### Життєвий цикл статусів замовлення

```text
Paid → Processing → Shipped → Delivered
  │        │
  └────────┴──→ Cancelled (повертає stock_quantity на склад в транзакції)
```

### 6.3. Генерація PDF-інвойсу

* Ендпоінт `GET /api/v1/orders/{orderId}/invoice` генерує валідний PDF-документ (`Content-Type: application/pdf`) за допомогою QuestPDF (або еквівалента для .NET).
* Обов'язковий вміст PDF: логотип/назва **TORQ**, унікальний `orderNumber` (`TORQ-2026-XXXXXX`), дата оформлення (UTC), дані отримувача, таблиця товарів (SKU, назва, кількість, ціна за одиницю, сума), `Subtotal`, `Tax`, `Shipping`, `Total Amount`.
* Доступ: виключно власник замовлення (`order.user_id == current_user_id`) або `Admin`.

---

## 7. Транзакційні сповіщення та Email-підсистема

### 7.1. Архітектура доставки (Transactional Outbox)

Відправка email ніколи не виконується синхронно всередині HTTP-запиту чекауту, щоб падіння SMTP не зірвало оплачене замовлення:

1. У межах тієї самої DB-транзакції, що й створення замовлення, у таблицю `outbox_messages` додається подія `OrderConfirmed`.
2. Фоновий воркер (`BackgroundService`) вичитує необроблені повідомлення, формує HTML + Plain-Text лист і відправляє його через `IEmailSender` (SMTP).
3. При тимчасовій помилці SMTP виконується retry з exponential backoff (до 5 спроб), після чого запис отримує статус `Failed` для розбору.

### 7.2. Типи листів у v1

* **Order Confirmation:** тема містить `orderNumber`, тіло містить перелік товарів і фінальну суму `totalAmount`.
* **Order Status Updated:** повідомлення при зміні статусу замовлення адміном (`Shipped`, `Cancelled`).

### 7.3. Інтеграція з Mailpit у Dev / QA

У локальному та CI Docker-середовищі роль SMTP-сервера виконує **Mailpit** (`SMTP :1025`, `Web UI & REST API :8025`). Автотести перевіряють фактичну доставку листів через `GET http://mailpit:8025/api/v1/messages`.

---

## 8. Адміністрування каталогу та замовлень

### 8.1. Можливості Admin Backoffice

* Створення нового товару (`POST /api/v1/admin/products`) із унікальним `sku` та `slug`.
* Редагування товару (`PUT /api/v1/admin/products/{id}`): зміна ціни, залишку, опису, категорії, бренду, статусу `is_active`.
* **Обов'язковий ефект:** кожна мутація товару фіксується в `audit_events` і негайно інвалідує Redis-кеш каталогу й картки товару.
* Перегляд усіх замовлень із фільтром за статусом (`GET /api/v1/admin/orders`).
* Перехід статусу замовлення (`PATCH /api/v1/admin/orders/{id}/status`) із валідацією дозволених переходів State Machine. При переході в `Cancelled` залишки атомарно повертаються на склад, а кеш каталогу інвалідується.

---

## 9. Accessibility (WCAG 2.2 AA) та UX-стандарти

### 9.1. Цільовий стандарт

Усі сторінки Next.js storefront та особистого кабінету повинні відповідати **WCAG 2.2 Level AA**.

### 9.2. Конкретні вимоги

* **Семантична розмітка:** коректні landmarks (`<header>`, `<nav>`, `<main>`, `<footer>`), кнопки як `<button>`, переходи як `<a href>`.
* **Клавіатурна навігація:** повне проходження ключових флоу (логін, фільтрація каталогу, додавання в кошик, заповнення форми чекауту) виключно клавіатурою (`Tab`, `Shift+Tab`, `Enter`, `Space`, `Escape`).
* **Skip Link:** першим фокусованим елементом сторінки є посилання «Перейти до основного вмісту».
* **Видимий фокус:** чіткий `focus-visible` контур з контрастністю ≥ 3:1 (заборонено `outline: none` без альтернативи).
* **Контрастність:** звичайний текст ≥ `4.5:1`, великий текст та UI-компоненти ≥ `3:1`.
* **Форми та помилки:** кожен `<input>` має прив'язаний `<label for="...">`; помилки валідації зв'язані через `aria-describedby` та оголошуються через `role="alert"` або `aria-live="polite"`.
* **Target Size:** мінімальний розмір інтерактивних елементів ≥ `24×24 CSS px` (WCAG 2.5.8 AA), рекомендований цільовий розмір основних кнопок — `44×44 CSS px`.
* **Reflow & Zoom:** коректне відображення при масштабі `200%` та на мобільному екрані `390×844` без горизонтального скролу.
* **Reduced Motion:** повага до `@media (prefers-reduced-motion: reduce)`.

---

## 10. Технічна архітектура

### 10.1. Високорівнева схема системи

```text
                       ┌───────────────────────────────────────┐
                       │     Browser / Playwright / k6 / ZAP   │
                       └──────────────────┬────────────────────┘
                                          │ HTTPS / HTTP
                         ┌────────────────┴────────────────┐
                         ▼                                 ▼
         ┌───────────────────────────────┐  ┌──────────────────────────────┐
         │   Next.js 15+ Storefront      │  │   .NET 9 Web API             │
         │   (App Router, React, TS)     │─▶│   Clean Architecture         │
         │   SSR · SEO · WCAG 2.2 AA     │  │   CQRS · FluentValidation    │
         └───────────────────────────────┘  └──────┬──────────┬──────────┬─┘
                                                   │          │          │
                                  EF Core / Npgsql │    Redis │     SMTP │
                                                   ▼          ▼          ▼
                                         ┌──────────────┐ ┌───────┐ ┌─────────┐
                                         │ PostgreSQL 16│ │Redis 7│ │ Mailpit │
                                         │ (Source of   │ │Cache &│ │ (Dev/QA │
                                         │  Truth + DB) │ │Limits │ │  SMTP)  │
                                         └──────────────┘ └───────┘ └─────────┘
```

### 10.2. Frontend (`apps/web`)

* **Фреймворк:** Next.js (App Router), React, TypeScript (strict mode).
* **Стилізація:** Tailwind CSS + `shadcn/ui` (Radix UI primitives для нативної доступності) + централізовані дизайн-токени у `globals.css`.
* **Валідація та контракти:** `Zod` + React Hook Form.
* **Архітектура модулів:** feature-sliced / domain folders (`features/catalog`, `features/cart`, `features/checkout`, `features/auth`, `features/admin`) без розмазування API-викликів по UI-компонентах.
* **Тестові селектори:** стабільні семантичні ролі (пріоритет `getByRole`/`getByLabel`) та `data-testid` лише там, де семантики недостатньо.

### 10.3. Backend (`apps/api` — .NET 9 Clean Architecture)

Чотири ізольовані проєкти із суворим напрямком залежностей до центру:

```text
Torq.Domain          ← Entities, Value Objects, Domain Exceptions, Enums (0 зовнішніх залежностей)
   ↑
Torq.Application     ← CQRS Commands/Queries (MediatR), FluentValidation, DTOs, Interfaces, Behaviors
   ↑
Torq.Infrastructure  ← EF Core (PostgreSQL), Redis Cache/RateLimit, PaymentAdapter, PdfGenerator, Mailpit SMTP, Outbox Worker
   ↑
Torq.WebApi          ← Controllers / Minimal API, Middlewares (ProblemDetails, SecurityHeaders, TraceId), Swagger/OpenAPI, HealthChecks
```

**Ключові патерни бекенду:**

* **CQRS + Validation Pipeline:** `MediatR` + `ValidationBehavior` (автоматичний прогін `FluentValidation` перед кожним Handler із поверненням RFC 7807 `400 Bad Request`).
* **Result Pattern / Domain Exceptions:** чіткий мапінг бізнес-помилок у стандартизовані HTTP-статуси без витоку стектрейсів.
* **Structured Middleware Pipeline:** `TraceIdMiddleware` → `SecurityHeadersMiddleware` → `ExceptionHandlingMiddleware` → `RateLimitingMiddleware` → `Authentication` → `Authorization`.

### 10.4. Ізольоване тестове середовище та QA Testing Harness

Для швидкого й детермінованого виконання тестів передбачено спеціальний режим `ASPNETCORE_ENVIRONMENT=Testing`:

1. **Ендпоінт скидання стану (`POST /api/v1/testing/reset`):**
* **Жорсткий інваріант:** реєструється в роутері **виключно** при `ASPNETCORE_ENVIRONMENT == "Testing"`. У `Production` та `Staging` повертає `404 Not Found`.
* Дія: виконує `TRUNCATE ... RESTART IDENTITY CASCADE` тестових таблиць у PostgreSQL, проганяє детермінований сідер (2 юзери `customer@torq.dev` / `customer2@torq.dev`, 1 адмін `admin@torq.dev`, 4 категорії, 4 бренди, 16 товарів із різними цінами та залишками, включно з 1 товаром із `stock = 1` для concurrency-тесту й 1 товаром із `stock = 0`) та виконує `FLUSHDB` у Redis і очищення скриньки Mailpit.

2. **Fault Injection / Chaos Config (`QA_FAULT_INJECTION_*`):**
* Керується змінними середовища (за замовчуванням усі `false`; **повністю вимкнено в `Production`**).
* Дозволяє вмикати контрольовані дефекти на окремому прогоні для верифікації здатності тестового фреймворку реально знаходити баги (деталі у Додатку D).

---

## 11. Модель даних та структура кешу

### 11.1. Загальні правила PostgreSQL

* Primary Keys: `UUID` (`uuid_generate_v4()` або .NET `Guid.CreateVersion7()`).
* Часові мітки: `timestamptz` виключно в `UTC`.
* Грошові суми: `numeric(18,2)` (ніколи `float`/`double`).
* Усі зовнішні ключі мають явні індекси та обмеження цілісності.

### 11.2. Схема основних таблиць

#### `users`

* `id` (PK, uuid)
* `email` (varchar(255), unique, not null, lowercase normalized)
* `password_hash` (text, not null)
* `full_name` (varchar(150), not null)
* `role` (varchar(32), not null: `customer | admin`)
* `is_active` (boolean, default `true`)
* `created_at`, `updated_at` (timestamptz)

#### `refresh_tokens`

* `id` (PK, uuid)
* `user_id` (FK → `users.id`, indexed)
* `token_family_id` (uuid, indexed)
* `token_hash` (varchar(128), unique, not null)
* `expires_at` (timestamptz, not null)
* `revoked_at` (timestamptz, nullable)
* `replaced_by_token_hash` (varchar(128), nullable)
* `created_at` (timestamptz)

#### `categories` та `brands`

* `id` (PK, uuid), `name` (varchar(100), not null), `slug` (varchar(120), unique, not null), `created_at`

#### `products`

* `id` (PK, uuid)
* `sku` (varchar(64), unique, not null)
* `slug` (varchar(180), unique, not null)
* `name` (varchar(200), not null)
* `short_description` (varchar(500), not null)
* `description` (text, not null)
* `price` (numeric(18,2), not null, `CHECK (price > 0)`)
* `stock_quantity` (integer, not null, `CHECK (stock_quantity >= 0)`)
* `category_id` (FK → `categories.id`, indexed)
* `brand_id` (FK → `brands.id`, indexed)
* `image_url` (varchar(500), not null)
* `image_alt` (varchar(255), not null)
* `is_active` (boolean, default `true`, indexed)
* `version` (bigint, not null, default `1` — Optimistic Concurrency Token)
* `created_at`, `updated_at` (timestamptz)

*Індекси:* `(is_active, category_id, price)`, `(is_active, brand_id, price)`, `slug`.

#### `carts` та `cart_items`

* `carts`: `id` (PK), `user_id` (FK → `users.id`, unique), `updated_at`.
* `cart_items`: `id` (PK), `cart_id` (FK → `carts.id` ON DELETE CASCADE), `product_id` (FK → `products.id`), `quantity` (int, `CHECK (quantity > 0)`), `added_at`. Unique: `(cart_id, product_id)`.

#### `orders` та `order_items`

* `orders`:
* `id` (PK, uuid)
* `order_number` (varchar(32), unique, not null)
* `user_id` (FK → `users.id`, indexed)
* `status` (varchar(32), not null: `paid | processing | shipped | delivered | cancelled`)
* `subtotal` (numeric(18,2), not null)
* `tax_amount` (numeric(18,2), not null)
* `shipping_amount` (numeric(18,2), not null)
* `total_amount` (numeric(18,2), not null)
* `currency` (varchar(3), default `'UAH'`)
* `shipping_address_json` (jsonb, not null)
* `payment_reference` (varchar(128), not null)
* `created_at`, `updated_at` (timestamptz)

* `order_items`:
* `id` (PK, uuid)
* `order_id` (FK → `orders.id` ON DELETE CASCADE)
* `product_id` (FK → `products.id`)
* `product_sku` (varchar(64), not null — immutable snapshot)
* `product_name` (varchar(200), not null — immutable snapshot)
* `unit_price` (numeric(18,2), not null — immutable snapshot)
* `quantity` (integer, not null, `CHECK (quantity > 0)`)
* `line_total` (numeric(18,2), not null)

#### `idempotency_records`

* `key` (PK, varchar(128))
* `user_id` (uuid, not null)
* `request_hash` (varchar(64), not null)
* `response_status_code` (int, not null)
* `response_body_json` (jsonb, not null)
* `created_at` (timestamptz, not null)
* `expires_at` (timestamptz, not null — TTL 24 години)

#### `outbox_messages`

* `id` (PK, uuid), `event_type` (varchar(100)), `payload_json` (jsonb), `status` (`pending | processed | failed`), `attempt_count` (int), `last_error` (text, nullable), `created_at`, `processed_at` (nullable).

#### `audit_events`

* `id` (PK, uuid), `actor_user_id` (uuid), `action` (varchar(100)), `entity_type` (varchar(64)), `entity_id` (varchar(64)), `diff_json` (jsonb), `trace_id` (varchar(64)), `created_at`.

### 11.3. Структура ключів Redis

```text
torq:catalog:version                     → integer (версія кешу каталогу)
torq:catalog:v{ver}:list:{queryHash}     → JSON (пагінований каталог, TTL 300s)
torq:catalog:facets:v{ver}               → JSON (категорії/бренди, TTL 900s)
torq:product:slug:{slug}                 → JSON (деталі товару, TTL 600s)
torq:ratelimit:{bucket}:{ip_or_user}     → Sliding window counter
torq:lock:idempotency:{userId}:{key}     → Короткий розподілений замок (TTL 15s) для паралельних дублів
```

---

## 12. REST API, контракти та обробка помилок

### 12.1. Конвенції API

* Базовий префікс: `/api/v1`.
* Формат: `application/json; charset=utf-8` (окрім PDF-інвойсу).
* Стандартизована документація: OpenAPI 3.1 / Swagger (`/swagger` у Development/Testing).
* Усі помилки повертаються у форматі **RFC 7807 Problem Details** із кастомним полем `errorCode` та `traceId`:

```json
{
  "type": "https://torq.dev/errors/insufficient-stock",
  "title": "Insufficient stock",
  "status": 409,
  "detail": "Requested quantity (5) exceeds available stock (1) for SKU 'TRQ-DRL-18V'.",
  "errorCode": "INSUFFICIENT_STOCK",
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01"
}
```

### 12.2. Каталог ендпоінтів

#### Auth

```text
POST   /api/v1/auth/register        # Реєстрація нового Customer
POST   /api/v1/auth/login           # Логін (Rate Limited)
POST   /api/v1/auth/refresh         # Ротація Refresh Token
POST   /api/v1/auth/logout          # Відкликання Refresh Token
GET    /api/v1/auth/me              # Профіль поточного користувача
```

#### Catalog (Public, Redis-cached)

```text
GET    /api/v1/products             # Пошук, фільтри, сортування, пагінація (X-Cache header)
GET    /api/v1/products/{slug}      # Картка товару (X-Cache header)
GET    /api/v1/categories           # Список категорій
GET    /api/v1/brands               # Список брендів
```

#### Cart (Authenticated)

```text
GET    /api/v1/cart                 # Поточний кошик + серверний розрахунок сум
POST   /api/v1/cart/items           # Додати товар { productId, quantity }
PATCH  /api/v1/cart/items/{itemId}  # Оновити кількість { quantity }
DELETE /api/v1/cart/items/{itemId}  # Видалити позицію
DELETE /api/v1/cart                 # Очистити кошик
```

#### Orders & Invoices (Authenticated, Ownership-guarded)

```text
POST   /api/v1/orders               # Checkout (обов'язковий header: Idempotency-Key)
GET    /api/v1/orders               # Історія власних замовлень
GET    /api/v1/orders/{orderId}     # Деталі замовлення (Owner або Admin)
GET    /api/v1/orders/{orderId}/invoice  # Завантаження PDF-інвойсу (Owner або Admin)
```

#### Admin Backoffice (Role: `admin`)

```text
POST   /api/v1/admin/products               # Створення товару + інвалідація Redis
PUT    /api/v1/admin/products/{id}          # Оновлення товару/ціни/залишку (expectedVersion) + інвалідація Redis
DELETE /api/v1/admin/products/{id}          # Soft-deactivation (is_active = false) + інвалідація Redis
GET    /api/v1/admin/orders                 # Усі замовлення системи
PATCH  /api/v1/admin/orders/{id}/status     # Зміна статусу замовлення + повернення складу при cancel
GET    /api/v1/admin/audit-logs             # Журнал аудиту адміністративних змін
```

#### System & Testing Harness

```text
GET    /health/live                 # Liveness probe (200 OK)
GET    /health/ready                # Readiness probe (перевіряє PostgreSQL + Redis)
GET    /metrics                     # Prometheus-сумісні метрики
POST   /api/v1/testing/reset        # ТІЛЬКИ ASPNETCORE_ENVIRONMENT=Testing (Reset DB + Seed + Flush Redis)
```

### 12.3. Стандартизовані коди бізнес-помилок

| HTTP Status | `errorCode` | Сценарій |
| --- | --- | --- |
| `400` | `VALIDATION_ERROR` | Помилка FluentValidation (масив `errors` по полях) |
| `401` | `UNAUTHORIZED` | Відсутній, невалідний або прострочений JWT |
| `403` | `FORBIDDEN` | Недостатня роль або спроба доступу до чужого ресурсу (IDOR) |
| `404` | `RESOURCE_NOT_FOUND` | Товар або замовлення не знайдено |
| `409` | `INSUFFICIENT_STOCK` | Запитана кількість перевищує залишок на складі |
| `409` | `CONCURRENCY_CONFLICT` | Конфлікт `version` при одночасному редагуванні товару |
| `409` | `EMAIL_ALREADY_EXISTS` | Повторна реєстрація існуючого email |
| `422` | `IDEMPOTENCY_KEY_MISSING` | Відсутній header `Idempotency-Key` при чекауті |
| `422` | `IDEMPOTENCY_PAYLOAD_MISMATCH` | Повторний ключ із іншим тілом запиту |
| `429` | `RATE_LIMIT_EXCEEDED` | Перевищено ліміт запитів (включає header `Retry-After`) |
| `502` | `PAYMENT_GATEWAY_ERROR` | Відмова або таймаут зовнішнього платіжного шлюзу |

---

## 13. Безпека, захист даних та OWASP Compliance

### 13.1. Захист за OWASP API Security Top 10

1. **API1 — Broken Object Level Authorization (BOLA/IDOR):** усі запити до замовлень, кошика та інвойсів перевіряють `resource.UserId == currentUser.Id || currentUser.IsAdmin`.
2. **API2 — Broken Authentication:** короткоживучі JWT, ротація refresh-токенів із детекцією повторного використання, захист від brute-force через Redis Rate Limiter.
3. **API3 — Broken Object Property Level Authorization:** строгі роздільні Request/Response DTO (ніякого прямого мапінгу HTTP-тіла в EF Core Entities; неможливо підмінити `role: "admin"` при реєстрації чи `price: 0.01` при чекауті).
4. **API4 — Unrestricted Resource Consumption:** обмеження розміру запиту (`1 MB`), `pageSize <= 48`, диференційовані ліміти Redis Rate Limiter:
   * `/api/v1/auth/login`: `5 запитів / 60 с` на IP+email (у `Testing` — конфігурується для автотестів `429`);
   * `/api/v1/orders`: `10 запитів / 60 с` на користувача;
   * публічний каталог: `120 запитів / 60 с` на IP.

5. **API5 — Broken Function Level Authorization:** декларативні політики `[Authorize(Policy = "AdminOnly")]` на всіх адмін-контролерах.
6. **Injection & XSS:** 100% параметризовані запити EF Core; строге React-екранування; санітизація текстових полів.
7. **Error Leakage:** у `Production` та `Testing` винятки ніколи не повертають stack trace, назви SQL-таблиць або версії внутрішніх бібліотек.

### 13.2. Обов'язкові HTTP Security Headers

Усі відповіді Web і API включають:

```text
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: camera=(), microphone=(), geolocation=()
Content-Security-Policy: default-src 'self'; img-src 'self' data: https:; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'
```

*(Заголовок `Strict-Transport-Security` додається на reverse-proxy / HTTPS termination у production).*

---

## 14. Нефункціональні вимоги, продуктивність та надійність

### 14.1. Цільові пороги продуктивності (SLA / Performance Budgets)

| Метрика | Цільовий поріг | Спосіб верифікації |
| --- | --- | --- |
| `GET /api/v1/products` (Redis HIT) | `p95 < 100 ms`, `p99 < 200 ms` | k6 Load Benchmark |
| `GET /api/v1/products` (PostgreSQL MISS) | `p95 < 250 ms` | k6 Cold Benchmark |
| `POST /api/v1/orders` (Checkout E2E) | `p95 < 450 ms` | k6 Checkout Scenario |
| Error rate під навантаженням (50 VUs) | `< 1.0%` | k6 Thresholds (CI Gate) |
| Frontend LCP (Largest Contentful Paint) | `< 2.5 s` | Lighthouse CI |
| Frontend CLS (Cumulative Layout Shift) | `< 0.1` | Lighthouse CI |
| Frontend TBT (Total Blocking Time) | `< 200 ms` | Lighthouse CI |
| Lighthouse Scores (Performance / A11y / Best Practices / SEO) | `>= 85 / >= 95 / >= 90 / >= 95` | Lighthouse CI |

### 14.2. Матриця деградації (Graceful Degradation Matrix)

| Відмова компонента | Очікувана поведінка системи |
| --- | --- |
| **Redis недоступний** | Каталог працює напряму через PostgreSQL (`X-Cache: BYPASS`); Rate Limiter переходить на локальний in-memory fallback; чекаут захищений DB-транзакцією та таблицею `idempotency_records`. |
| **Payment Gateway повертає 500 / Timeout** | Транзакція БД відкочується, залишки на складі не зменшуються, кошик залишається незмінним, UI показує дружній алерт із кнопкою повторної спроби. |
| **SMTP / Mailpit недоступний** | Замовлення успішно створюється (`201 Created`); лист залишається у `outbox_messages` зі статусом `pending` та автоматично відправляється після відновлення SMTP. |
| **PostgreSQL недоступний** | `/health/ready` повертає `503 Service Unavailable`; API повертає RFC 7807 `503` без витоку connection string. |

### 14.3. Політика міграцій БД

* Усі зміни схеми оформлюються через версіоновані EF Core Migrations (`apps/api/src/Torq.Infrastructure/Persistence/Migrations`).
* Заборонені деструктивні зміни колонок без попереднього етапу сумісності.
* У Docker-середовищі міграції проганяються керованим startup-кроком перед відкриттям readiness probe.

---

## 15. Observability та технічна діагностика

* **Structured JSON Logging (Serilog):** кожен запис містить `timestamp`, `level`, `traceId`, `requestPath`, `statusCode`, `elapsedMs`, `userId` (якщо авторизований), `cacheStatus`.
* **Log Redaction Policy:** категорично заборонено логувати паролі, заголовки `Authorization`, `Cookie`, значення `refresh_token` або повні дані платіжних методів.
* **Health Checks:**
  * `/health/live` — перевіряє життєздатність процесу.
  * `/health/ready` — перевіряє активне з'єднання з PostgreSQL та Redis.

* **Prometheus Metrics (`/metrics`):** `http_requests_total`, `http_request_duration_seconds`, `torq_cache_hits_total`, `torq_cache_misses_total`, `torq_orders_created_total`, `torq_stock_conflicts_total`.

---

## 16. Quality Engineering та багаторівнева архітектура тестування

Цей розділ визначає повний **9-рівневий контур забезпечення якості** платформи TORQ. Усі перевірки автоматизовані, детерміновані та інтегровані у CI/CD.

### 16.1. Піраміда та матриця тестових шарів

| Рівень | Тип тестування | Інструментарій | Що верифікує | Цільовий обсяг (v1) |
| --- | --- | --- | --- | --- |
| **L1** | Unit-тести (Backend + Frontend) | `xUnit`, `FluentAssertions`, `NSubstitute` · `Vitest`, `RTL` | Доменні інваріанти, розрахунок сум/ПДВ/доставки, переходи статусів, валідатори, React-компоненти | 20–25 тестів |
| **L2** | Інтеграційні тести (.NET + Containers) | `WebApplicationFactory`, `Testcontainers` (`PostgreSQL`, `Redis`) | Реальні SQL-міграції, конкурентне списання останньої одиниці товару (`Zero Overselling`), Redis-інвалідація, Outbox | 10–12 тестів |
| **L3** | API, Контракти, БД, Redis & Email | `Playwright API`, `Zod`, `pg`, `ioredis`, `Mailpit API` | CRUD, валідація JSON-схем, прямі SQL-асерти в PostgreSQL, перевірка `X-Cache` + TTL у Redis, перевірка доставки листів | 15–18 тестів |
| **L4** | Гібридні UI E2E + Chaos/Mocking | `Playwright TS` (Chromium, Firefox, Mobile) | API-авторизація (`storageState`), критичні покупки, парсинг завантаженого PDF-інвойсу, моки `500`/timeout/`[]` через `page.route()` | 8–10 сценаріїв |
| **L5** | Візуальна регресія («тести з фото») | `Playwright Visual` (`toHaveScreenshot` у Linux Docker) | Піксельне порівняння Головної, Каталогу, Картки товару та Чекауту (Desktop `1440×900` + Mobile `390×844`) з маскуванням динаміки | 6–8 еталонів |
| **L6** | Безпека (Automated + DAST) | `Playwright Security` + `OWASP ZAP Baseline` | BOLA/IDOR, RBAC, підробка JWT, SQLi/XSS, Redis Rate Limiting (`429`), Security Headers, відсутність стектрейсів + DAST-звіт | 8–10 тестів + ZAP |
| **L7** | Доступність (Accessibility) | `@axe-core/playwright` + Keyboard Suite | WCAG 2.2 AA аудит ключових сторінок, повна клавіатурна навігація, видимий фокус, `aria`-атрибути, target sizes | 5 сторінок + 2 флоу |
| **L8** | Продуктивність (Backend + Frontend) | `k6` + `Lighthouse CI` | Load-тест 50 VUs, бенчмарк **Cold PostgreSQL vs Warm Redis**, перевірка Core Web Vitals (LCP, CLS, TBT) | 2 k6 скрипти + LHCI |
| **L9** | SEO-тестування | `Playwright SEO Suite` + `Lighthouse SEO` | SSR HTML до JS, `title`/`meta`/`canonical`/OG, JSON-LD `Product`, `robots.txt`/`sitemap.xml`, один `h1`, `alt`, биті лінки | 1 комплексний сьют |

### 16.2. Детальні вимоги до кожного рівня

#### L1 — Unit-тести

* **Backend (`Torq.UnitTests`):**
* Розрахунок `OrderPricingCalculator`: ПДВ `20%`, безкоштовна доставка від `5000 UAH`, коректне округлення копійок.
* Доменна сутність `Product`: заборона від'ємної ціни, заборона списання залишку нижче нуля.
* `OrderStateMachine`: дозволені та заборонені переходи статусів (напр., `Delivered → Cancelled` заборонено).
* `FluentValidation` для реєстрації, чекауту та створення товару.

* **Frontend (`apps/web/tests/unit`):**
* Форматування валюти, розрахунок підсумку кошика, рендер картки товару зі статусом «Немає в наявності» (disabled кнопка покупки), рендер алерта помилки.

#### L2 — Інтеграційні тести бекенду (`Torq.IntegrationTests`)

* Піднімають ізольовані Docker-контейнери `postgres:16-alpine` та `redis:7-alpine` автоматично через **Testcontainers**.
* **Обов'язкові кейси:**
1. *Concurrency Overselling Test:* 10 паралельних запитів `POST /api/v1/orders` на товар із `stock_quantity = 1` → рівно **1** отримує `201 Created`, інші **9** отримують `409 INSUFFICIENT_STOCK`, залишок у PostgreSQL дорівнює строго `0`.
2. *Idempotency Replay Test:* повторний запит із тим самим `Idempotency-Key` не списує склад вдруге й повертає той самий `orderId`; той самий ключ з іншою адресою повертає `422`.
3. *Redis Cache Invalidation Test:* запит каталогу записує ключ у Redis → оновлення ціни адміном інкрементує `torq:catalog:version` та видаляє ключ товару → наступний `GET` повертає нову ціну.
4. *Order Cancellation Stock Restore:* скасування замовлення адміном повертає `stock_quantity` назад у PostgreSQL.

#### L3 — API, Контракти (`Zod`), PostgreSQL (`pg`), Redis (`ioredis`) та Email (`Mailpit`)

* **Contract Validation:** усі відповіді `GET /products`, `GET /products/{slug}`, `POST /orders`, `GET /auth/me` проходять строгу перевірку `Zod`-схемами (`qa/src/schemas/`). Будь-яка несподівана зміна поля чи типу ламає тест.
* **Direct DB Verification (`pg`):** після `POST /api/v1/orders` тест напряму виконує `SELECT status, total_amount FROM orders WHERE id = $1` та `SELECT stock_quantity FROM products WHERE id = $2` і звіряє з API-відповіддю.
* **Direct Redis Verification (`ioredis`):**
* Після першого `GET /products` тест перевіряє `X-Cache: MISS` і наявність ключа в Redis із `TTL > 0`.
* Після другого `GET /products` перевіряє `X-Cache: HIT`.
* Після `PUT /admin/products/{id}` перевіряє, що `torq:catalog:version` збільшився, а старий ключ товару видалений (`EXISTS == 0`).

* **Email Verification (`Mailpit`):** після оформлення замовлення тест опитує `GET /api/v1/messages` у Mailpit (з polling до 10 с) і перевіряє отримувача, наявність `orderNumber` та точної суми у тілі листа.

#### L4 — Гібридні UI E2E + Chaos/Network Mocking

* **Hybrid State Setup:** підготовка користувача, авторизація (`storageState`) та, де потрібно, наповнення кошика виконуються через API за < 100 мс; браузер тестує саме користувацьку взаємодію.
* **Обов'язкові E2E-сценарії:**
1. Пошук + комбінована фільтрація (категорія + бренд + діапазон цін + сортування) + перевірка синхронізації URL-параметрів.
2. Повний шлях покупки: картка товару → кошик → чекаут → сторінка підтвердження → історія замовлень.
3. **Перевірка PDF-інвойсу:** клік «Завантажити інвойс» → перехоплення download → парсинг тексту PDF (`pdf-parse`) → асерт на `orderNumber`, SKU та `totalAmount`.
4. Адмін-флоу: зміна ціни товару в адмінці → миттєве відображення нової ціни на вітрині (без stale-кешу).
5. **Mobile Viewport (`390×844`):** проходження каталогу та кошика на мобільному екрані.

* **Chaos / Network Mocking (`page.route`):**
1. `POST /api/v1/orders` повертає `502 PAYMENT_GATEWAY_ERROR` → UI показує зрозуміле повідомлення про помилку оплати, не переходить на екран успіху та **зберігає товари в кошику**.
2. `GET /api/v1/products` повертає порожній список `[]` → коректний Empty State із кнопкою «Скинути фільтри».
3. Затримка відповіді `3000 ms` → коректний loading indicator, кнопка «Оформити замовлення» заблокована (`disabled`) проти подвійного кліку.

#### L5 — Візуальна регресія («тести з фото»)

* Еталонні скріншоти зберігаються в репозиторії (`qa/tests/visual/__snapshots__`) та генеруються/перевіряються **виключно в офіційному Linux Docker-образі ``mcr.microsoft.com/playwright``** для усунення розбіжностей рендерингу шрифтів між Windows/macOS і Linux CI.
* Покриті сторінки (Desktop `1440×900` та Mobile `390×844`): Головна, Каталог з активним фільтром, Картка товару, Кошик/Чекаут.
* Динамічні елементи (дати, номери замовлень) маскуються параметром `mask`; допустимий поріг `maxDiffPixelRatio: 0.01`.

#### L6 — Тестування безпеки (Automated + OWASP ZAP)

* **Автоматизований Playwright Security Suite:**
1. *IDOR / BOLA:* `Customer A` запитує замовлення та PDF-інвойс `Customer B` → строго `403`.
2. *RBAC Bypass:* `Customer` викликає `POST/PUT/DELETE /api/v1/admin/products` → строго `403`.
3. *JWT Tampering:* токен зі зміненим payload (`role: admin`) або алгоритмом `none` → строго `401`.
4. *Mass Assignment / Price Tampering:* передача `role: "admin"` при реєстрації або `totalAmount: 1` при чекауті ігнорується/відхиляється сервером.
5. *SQLi & XSS:* передача `' OR 1=1; --` у `?q=` та `<script>window.__xss=true</script>` у `shippingAddress` — відсутність `500`, відсутність виконання скрипту в DOM.
6. *Brute-Force Rate Limit:* 6+ послідовних запитів на `/api/v1/auth/login` повертають `429 RATE_LIMIT_EXCEEDED` із заголовком `Retry-After`.
7. *Security Headers & Error Leakage:* перевірка всіх обов'язкових заголовків (розділ 13.2) та відсутності `System.`, `Npgsql`, `at Torq.` у тілі помилок.

* **DAST (`OWASP ZAP Baseline`):** окремий крок у CI запускає контейнер `ghcr.io/zaproxy/zaproxy` проти `http://web:3000` та `http://api:8080/swagger/v1/swagger.json`, генеруючи HTML/Markdown звіт, який прикріплюється до артефактів пайплайну.

#### L7 — Доступність (Accessibility)

* `@axe-core/playwright` з тегами `['wcag2a', 'wcag2aa', 'wcag21aa', 'wcag22aa']` запускається на 5 сторінках (Головна, Каталог, Товар, Кошик/Чекаут, Логін).
* Будь-яке порушення рівня `critical` або `serious` **валить тест**; повний JSON-звіт `violations` прикріплюється як вкладення в **Allure Report**.
* Тест клавіатурної навігації: логін та додавання товару в кошик виключно через `page.keyboard.press('Tab' | 'Enter')` із перевіркою, що `document.activeElement` має видимий focus-індикатор.

#### L8 — Продуктивність (`k6` + `Lighthouse CI`)

* **`k6` Backend Scripts (`qa/performance/k6/`):**
1. `catalog-load.js`: прогрів + 50 VUs протягом 60 с (перегляд каталогу, фільтри, картка товару). Пороги: `http_req_duration{cache:hit}: ['p(95)<100']`, `http_req_failed: ['rate<0.01']`.
2. `redis-vs-db-benchmark.js`: порівняльний замір latency для холодного запиту (PostgreSQL) проти гарячого (Redis) з виведенням різниці у summary-звіт.
3. `checkout-stress.js`: навантаження на auth + cart + checkout із унікальними `Idempotency-Key`.

* **`Lighthouse CI` (`qa/performance/lighthouse/lighthouserc.json`):**
* Прогін по `/`, `/catalog`, `/products/{seed-slug}` із жорсткими асертами: `performance >= 0.85`, `accessibility >= 0.95`, `best-practices >= 0.90`, `seo >= 0.95`, `largest-contentful-paint <= 2500`, `cumulative-layout-shift <= 0.1`.

#### L9 — SEO-тестування (`qa/tests/seo/`)

* **SSR Verification:** прямий HTTP-запит `request.get('/products/bosch-gsr-18v-50')` без браузера → парсинг сирого HTML → перевірка, що назва товару, ціна, `<h1>`, `<title>`, `meta description`, `canonical`, OpenGraph та `<script type="application/ld+json">` присутні до запуску JS.
* **JSON-LD Validation:** парсинг і `Zod`-валідація об'єкта `Product` (`@type: "Product"`, `offers.price`, `offers.priceCurrency: "UAH"`, `offers.availability`).
* **Site Crawl & Technical SEO:**
* `GET /robots.txt` містить `Disallow: /admin`, `Disallow: /checkout`, `Sitemap:`.
* `GET /sitemap.xml` повертає валідний XML з активними товарами.
* Усі внутрішні `<a href>` на головній та в каталозі повертають HTTP `< 400`.
* Усі `<img>` на сторінках мають непорожній `alt` та `naturalWidth > 0`.

### 16.3. Ізольований Docker-стенд для тестування (`docker/docker-compose.qa.yml`)

Увесь стек піднімається однією командою `docker compose -f docker/docker-compose.qa.yml up -d --build`:

| Сервіс | Образ / Збірка | Особливість для QA |
| --- | --- | --- |
| `postgres-test` | `postgres:16-alpine` | `tmpfs: /var/lib/postgresql/data` (in-memory БД для миттєвого запуску та повної ізоляції) |
| `redis-test` | `redis:7-alpine` | Окрема тестова інстанція без persistence |
| `mailpit` | `axllent/mailpit:latest` | Перехоплення всіх SMTP-листів + REST API `:8025` |
| `api` | `apps/api/Dockerfile` | `ASPNETCORE_ENVIRONMENT=Testing`, healthcheck `/health/ready` |
| `web` | `apps/web/Dockerfile` | Production build Next.js, залежить від healthy `api` |
| `zap` | `ghcr.io/zaproxy/zaproxy:stable` | `profiles: ["security"]`, запускається на вимогу або в CI |

---

## 17. CI/CD Quality Gates та звітність

### 17.1. Пайплайн GitHub Actions

#### Workflow 1: `ci-quality-gate.yml` (на кожен Pull Request і push у `main`)

```text
Stage 1: Static Analysis & Unit (~45s)
  ├── Job: backend-unit-and-integration
  │     ├── dotnet format --verify-no-changes
  │     ├── dotnet test Torq.UnitTests
  │     └── dotnet test Torq.IntegrationTests (Testcontainers PG + Redis)
  └── Job: frontend-lint-and-unit
        ├── eslint + prettier + tsc --noEmit
        └── vitest run

Stage 2: Docker Full-Stack QA (~2–3 min, після успіху Stage 1)
  ├── Підняття docker-compose.qa.yml + очікування /health/ready
  ├── Job: api-db-redis-security-seo (API + Zod + PG + Redis + Mailpit + Security + SEO)
  ├── Job: e2e-a11y (Playwright Sharding 1/2 та 2/2 для прискорення)
  └── Job: visual-regression (запуск у mcr.microsoft.com/playwright)

Stage 3: Performance & DAST (на PR у main / nightly / workflow_dispatch)
  ├── Job: k6-load-benchmark
  ├── Job: lighthouse-ci
  └── Job: owasp-zap-baseline

Stage 4: Unified Reporting (always())
  ├── Злиття allure-results з усіх шардів та джоб
  ├── Генерація Allure Report (зі скріншотами, відео падінь, Playwright Trace, axe JSON)
  ├── Автодеплой живого Allure Report на GitHub Pages
  └── Публікація зведеної таблиці метрик у GitHub Actions Job Summary
```

### 17.2. Блокуючі Quality Gates (Merge Criteria)

Pull Request не може бути змерджений у `main`, якщо:

* впав хоча б один Unit, Integration (Testcontainers), API/Contract, E2E, Security, A11y (critical/serious) або SEO тест;
* ESLint / TypeScript / `dotnet build` мають помилки;
* візуальний diff перевищує поріг без явного оновлення еталонів;
* `k6` порушив поріг `p95` або `error rate >= 1%`;
* `Lighthouse CI` не пройшов мінімальні бали `Accessibility >= 95` або `SEO >= 95`.

---

## 18. QA-артефакти та управління дефектами

Окрім автоматизованого коду, репозиторій містить повний набір артефактів рівня Senior/Middle QA у директорії `/docs`:

1. **`docs/test-plan.md`** — Risk-Based Test Plan (обсяг, ризики P0/P1, середовища, критерії входу/виходу).
2. **`docs/test-strategy.md`** — піраміда тестування, архітектурна діаграма (Mermaid), політика керування тестовими даними та боротьби з flaky-тестами.
3. **`docs/traceability-matrix.md`** — Requirements Traceability Matrix (RTM): зв'язок `Вимога ТЗ → ID тест-кейсу → Шлях до автотесту → Рівень перевірки`.
4. **`docs/checklists/`** — структуровані чек-листи: `smoke.md`, `regression.md`, `security-owasp.md`, `accessibility-wcag.md`, `seo-audit.md`.
5. **`docs/postman/`** — експортована Postman Collection (`torq-api.postman_collection.json`) + `torq-local.postman_environment.json` з автотестами у вкладці Tests.
6. **Еталонні баг-репорти (GitHub Issues):** із використанням режиму Fault Injection (Додаток D) створюються 5 реальних відтворюваних баг-репортів у GitHub Issues (із фіксованим шаблоном: Environment, Steps to Reproduce, Expected vs Actual, Severity/Priority, HAR/API logs, скріншот Allure Trace та лінк на failing test і фікс-PR).

---

## 19. Roadmap реалізації та критерії готовності релізів

### 19.1. Fast-Track план реалізації Committed v1 (7 днів)

| Фаза / День | Фокус | Ключові Deliverables | Exit Gate |
| --- | --- | --- | --- |
| **Phase 0 (День 1)** | Інфраструктура та скелет | Монорепо, `docker-compose.qa.yml` (PG+Redis+Mailpit), Clean Architecture скелет `.NET 9`, Next.js скелет, EF Core схема + міграції + сідер + `/api/v1/testing/reset` | `docker compose up` піднімає здорові контейнери; `/health/ready` = `200` |
| **Phase 1 (День 2)** | MVP Backend + Frontend | Auth (JWT + Rotation), Catalog + Redis Cache-Aside & Invalidation, Cart, Checkout (`Idempotency-Key` + транзакційне списання + PDF-інвойс + Outbox Email), Admin CRUD, SSR Next.js сторінки + SEO + WCAG | Повний шлях покупки та адмін-редагування працюють локально |
| **Phase 2 (День 3)** | L1 Unit + L2 Testcontainers | `Torq.UnitTests` (xUnit), `apps/web` Vitest, `Torq.IntegrationTests` (Testcontainers PG+Redis: concurrency overselling, idempotency, Redis invalidation) | 100% зелених `dotnet test` та `vitest run` |
| **Phase 3 (День 4)** | L3 API, Zod, DB, Redis, Mailpit | Каркас `/qa` (Playwright TS, API-клієнти, `pg`, `ioredis`, `Mailpit`, кастомні фікстури, `Zod`-схеми) + 15–18 тестів | Контракти, БД, кеш і доставка листів верифіковані автотестами |
| **Phase 4 (День 5)** | L4 E2E/Chaos + L5 Visual + L7 A11y + L9 SEO | POM + гібридні E2E (PDF check, Chaos `page.route`), Visual snapshots у Docker, `axe-core` + Keyboard, SEO SSR/JSON-LD сьют | Усі UI/Visual/A11y/SEO тести зелені з 0 flaky за 5 прогонів |
| **Phase 5 (День 6)** | L6 Security + L8 Performance | Playwright Security suite (IDOR, RBAC, SQLi/XSS, Rate Limit 429, Headers) + `k6` (Redis vs DB) + `Lighthouse CI` + `OWASP ZAP` | Усі пороги SLA/Security/Web Vitals підтверджені |
| **Phase 6 (День 7)** | CI/CD, Allure Pages & Упаковка | GitHub Actions pipeline + автодеплой Allure Report на GitHub Pages + `/docs` артефакти + 5 еталонних баг-репортів через Fault Injection + вітринний `README.md` | Зелений CI на `main`, живий URL Allure Report, чиста історія PR |

### 19.2. Критерії готовності релізу Committed v1 (Definition of Done)

Реліз v1 вважається завершеним, якщо виконано всі умови:

* [ ] Увесь стек (Next.js, .NET API, PostgreSQL, Redis, Mailpit) запускається однією командою `docker compose`.
* [ ] Конкурентний тест на останню одиницю товару гарантовано виключає overselling (`stock_quantity >= 0`).
* [ ] `Idempotency-Key` запобігає дублюванню замовлень і фінансових списань.
* [ ] Redis кешує каталог (`X-Cache: HIT`) та миттєво інвалідує його при адмін-змінах або покупці.
* [ ] Падіння Redis або SMTP не зупиняє базовий функціонал магазину (Graceful Degradation).
* [ ] Усі 9 рівнів тестування (L1–L9) автоматизовані й проходять у GitHub Actions.
* [ ] Живий інтерактивний **Allure Report** доступний у один клік на GitHub Pages.
* [ ] Заповнена Manual QA документація в `/docs` (Test Plan, Strategy, RTM, Checklists, Postman) та оформлені 5 зразкових баг-репортів у GitHub Issues.
* [ ] `README.md` містить бейджі CI, посилання на Allure Report, архітектурну Mermaid-схему, інструкцію запуску в 2 команди та реальні метрики прогону.

---

## 20. Додатки

### Додаток A. Матриця прав доступу (RBAC & Ownership Matrix)

| Операція / Ендпоінт | Guest | Customer (свій ресурс) | Customer (чужий ресурс) | Admin |
| --- | --- | --- | --- | --- |
| Перегляд каталогу, пошук, картка товару | ✅ | ✅ | ✅ | ✅ |
| `robots.txt`, `sitemap.xml` | ✅ | ✅ | ✅ | ✅ |
| Керування кошиком | ❌ (`401`) | ✅ | ❌ (`403`) | ✅ |
| Оформлення замовлення (`POST /orders`) | ❌ (`401`) | ✅ | — | ✅ |
| Перегляд деталей замовлення та PDF-інвойсу | ❌ (`401`) | ✅ | ❌ (`403`) | ✅ |
| CRUD товарів, зміна цін і залишків (`/admin/products`) | ❌ (`401`) | ❌ (`403`) | ❌ (`403`) | ✅ |
| Перегляд усіх замовлень та зміна статусу (`/admin/orders`) | ❌ (`401`) | ❌ (`403`) | ❌ (`403`) | ✅ |
| Перегляд Audit Logs (`/admin/audit-logs`) | ❌ (`401`) | ❌ (`403`) | ❌ (`403`) | ✅ |
| `POST /api/v1/testing/reset` (`Testing` env only) | ✅ (Testing) | ✅ (Testing) | — | ✅ (Testing) |
| `POST /api/v1/testing/reset` (`Production` env) | ❌ (`404`) | ❌ (`404`) | ❌ (`404`) | ❌ (`404`) |

---

### Додаток B. Рекомендована структура монорепозиторію

```text
torq-commerce/
├── .github/
│   ├── ISSUE_TEMPLATE/
│   │   └── bug_report.yml          # Стандартизований шаблон баг-репорту
│   └── workflows/
│       ├── ci-quality-gate.yml     # Lint + Unit + Testcontainers + Full QA + Allure Pages
│       └── ci-perf-security.yml    # k6 + Lighthouse CI + OWASP ZAP
├── apps/
│   ├── api/                        # .NET 9 Clean Architecture
│   │   ├── src/
│   │   │   ├── Torq.Domain/
│   │   │   ├── Torq.Application/
│   │   │   ├── Torq.Infrastructure/
│   │   │   └── Torq.WebApi/
│   │   ├── tests/
│   │   │   ├── Torq.UnitTests/
│   │   │   └── Torq.IntegrationTests/  # WebApplicationFactory + Testcontainers
│   │   └── Dockerfile
│   └── web/                        # Next.js 15+ (App Router, React, TS)
│       ├── src/
│       │   ├── app/
│       │   ├── features/
│       │   ├── components/
│       │   └── lib/
│       ├── tests/unit/             # Vitest + React Testing Library
│       └── Dockerfile
├── qa/                             # Full-Spectrum QA Framework (TypeScript)
│   ├── src/
│   │   ├── api/                    # AuthClient, CatalogClient, CartClient, OrderClient, MailpitClient
│   │   ├── clients/                # PostgresClient (pg), RedisClient (ioredis)
│   │   ├── fixtures/               # authUser, adminUser, resetTestState, apiClients
│   │   ├── pages/                  # POM: CatalogPage, ProductPage, CartPage, CheckoutPage, AdminPage
│   │   ├── schemas/                # Zod-схеми контрактів API та JSON-LD
│   │   └── utils/                  # Data Builders, PDF Parser, Env Config
│   ├── tests/
│   │   ├── api/                    # CRUD, Contracts, PostgreSQL, Redis Cache, Mailpit
│   │   ├── e2e/                    # Гібридні UI-флоу, PDF-інвойс, Chaos/Mocking
│   │   ├── visual/                 # Скріншотні тести (Desktop + Mobile)
│   │   ├── security/               # IDOR, RBAC, JWT, SQLi/XSS, Rate Limit, Headers
│   │   ├── a11y/                   # Axe-core WCAG 2.2 AA + Keyboard Navigation
│   │   └── seo/                    # SSR HTML, Meta, JSON-LD, Sitemap, Broken Links
│   ├── performance/
│   │   ├── k6/                     # catalog-load.js, redis-vs-db-benchmark.js, checkout-stress.js
│   │   └── lighthouse/             # lighthouserc.json
│   ├── playwright.config.ts
│   └── package.json
├── docker/
│   └── docker-compose.qa.yml       # Web + API + PostgreSQL(tmpfs) + Redis + Mailpit + ZAP
├── docs/
│   ├── technical-specification.md  # Цей документ
│   ├── test-plan.md
│   ├── test-strategy.md
│   ├── traceability-matrix.md
│   ├── checklists/
│   └── postman/
└── README.md                       # Вітрина проєкту для рекрутера та техліда
```

---

### Додаток C. Архітектурні інваріанти (Reference Architecture Rules)

1. `Torq.Domain` не має жодних залежностей від EF Core, Redis, HTTP або зовнішніх бібліотек.
2. Заборонено довіряти ціні, валюті, знижці або ролі, переданій із клієнта.
3. PostgreSQL є єдиним джерелом істини; Redis ніколи не розглядається як постійне сховище.
4. Залишок товару `stock_quantity` ніколи не може набувати від'ємного значення на рівні БД (`CHECK constraint`) і домену.
5. Кожна мутація товару в адмінці або успішний чекаут обов'язково інвалідують пов'язані ключі Redis.
6. Жоден захищений контролер не покладається лише на UI-приховування кнопок.
7. `/api/v1/testing/reset` та `QA_FAULT_INJECTION_*` фізично не реєструються у `Production`.
8. Усі відповіді з помилками слідують RFC 7807 і не містять стектрейсів.
9. Скріншоти візуальної регресії знімаються та порівнюються у єдиному Linux Docker-середовищі.
10. Жоден автотест не використовує довільні `waitForTimeout()` — лише web-first assertions та polling стану.

---

### Додаток D. Матриця Fault Injection (для верифікації QA-фреймворку та баг-репортів)

У режимі `Testing` можна точково активувати один із прапорців середовища, щоб підтвердити відсутність «завжди зелених» (false-negative) тестів і задокументувати еталонні баг-репорти у GitHub Issues:

| Прапорець середовища | Дефект, який імітується | Який тест-шар зобов'язаний його зловити |
| --- | --- | --- |
| `QA_FAULT_SKIP_REDIS_INVALIDATION=true` | При зміні ціни адміном кеш Redis не скидається | L2 (Testcontainers), L3 (API + Redis), L4 (E2E Admin→Storefront) |
| `QA_FAULT_DISABLE_ORDER_OWNERSHIP=true` | Вимикається перевірка власника на `GET /orders/{id}/invoice` (IDOR) | L6 (Security BOLA/IDOR test) |
| `QA_FAULT_ALLOW_NEGATIVE_STOCK=true` | Знімається перевірка достатності залишку при конкурентному чекауті | L2 (Concurrency Overselling test) |
| `QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST=true` | Прибирається `alt` у фото товару та псується контраст кнопки «Купити» | L7 (Axe-core A11y), L9 (SEO Suite), L5 (Visual) |
| `QA_FAULT_PAYMENT_GATEWAY_500=true` | Платіжний шлюз повертає `502` на чекауті | L4 (E2E Checkout Error Handling + перевірка збереження кошика) |

---

### Додаток E. Ключові End-to-End User Flows

#### E.1. Повний цикл покупки (Happy Path + DB + Redis + Email + PDF)

```text
1. Guest відкриває /catalog (Next.js SSR повертає HTML із товарами, API віддає X-Cache: MISS → пише в Redis).
2. Користувач фільтрує за категорією "Електроінструмент" і брендом "Bosch", переходить на картку товару.
3. Авторизується (JWT + Refresh cookie), додає товар (qty = 1) у кошик.
4. Відкриває /checkout, заповнює адресу, натискає «Оплатити» (фронт генерує UUID Idempotency-Key).
5. Backend у транзакції списує stock_quantity, проводить оплату через PaymentAdapter, зберігає Order + Outbox Event, чистить кошик і інвалідує Redis.
6. Outbox Worker відправляє лист-підтвердження у Mailpit.
7. Користувач переходить у /account/orders, відкриває замовлення та скачує PDF-інвойс із точною сумою і SKU.
```

#### E.2. Конкурентне замовлення останньої одиниці товару (Zero Overselling)

```text
1. У товару "Перфоратор Makita HR2470" залишок stock_quantity = 1.
2. Customer A та Customer B одночасно відправляють POST /api/v1/orders із різними Idempotency-Key.
3. Атомарний умовний UPDATE у PostgreSQL пропускає лише одну транзакцію.
4. Перший покупець отримує 201 Created; другий отримує 409 INSUFFICIENT_STOCK і зрозумілий алерт у UI.
5. У БД stock_quantity = 0; Redis-кеш товару оновлено як OutOfStock.
```

#### E.3. Зміна ціни адміном та миттєва інвалідація кешу

```text
1. Каталог та картка товару прогріті в Redis (X-Cache: HIT).
2. Admin змінює ціну товару з 4500 UAH на 4200 UAH через PUT /api/v1/admin/products/{id}.
3. Backend оновлює рядок у PostgreSQL, пише Audit Event, інкрементує torq:catalog:version і видаляє ключ товару в Redis.
4. Наступний запит покупця миттєво бачить 4200 UAH (X-Cache: MISS → свіжий кеш).
```

#### E.4. Спроба IDOR-атаки на чужий інвойс

```text
1. Customer A оформлює замовлення №1001.
2. Customer B, маючи власний валідний JWT, виконує GET /api/v1/orders/{order_1001_id}/invoice.
3. Application Layer порівнює order.UserId != currentUser.Id і роль != admin.
4. Сервер негайно повертає 403 Forbidden (RFC 7807) без генерації PDF і без розкриття даних замовлення.
```

---

### Додаток F. Plain-Language Business Rules Index & Glossary

#### Ключові бізнес-правила

1. Ціна замовлення завжди фіксується сервером на момент чекауту (snapshot) і не змінюється після майбутніх редагувань каталогу.
2. Залишок на складі ніколи не може стати меншим за `0`.
3. Повторний чекаут із тим самим `Idempotency-Key` і тим самим payload повертає існуюче замовлення, не створюючи дубль.
4. Покупець бачить тільки власні замовлення, кошик та PDF-інвойси.
5. Кожна зміна ціни або залишку негайно робить старий кеш Redis недійсним.
6. Збій оплати або SMTP ніколи не призводить до втрати даних кошика чи розходження складу.
7. Публічні сторінки каталогу й товарів повинні бути повністю читабельними у сирому SSR HTML без JavaScript.

#### Glossary

| Термін | Просте пояснення |
| --- | --- |
| **Clean Architecture** | Організація бекенду шарами, де бізнес-правила (`Domain`) повністю ізольовані від БД, кешу та фреймворків. |
| **Cache-Aside + Versioned Namespace** | Патерн кешування, де читання спершу йде в Redis, а при зміні даних збільшується номер версії ключа, миттєво відсікаючи старі списки. |
| **Idempotency-Key** | Унікальний ключ клієнта для фінансового запиту, який гарантує, що повторний клік або мережевий збій не спише гроші двічі. |
| **Transactional Outbox** | Збереження події (напр., відправки email) у БД в одній транзакції із замовленням для гарантованої доставки без блокування клієнта. |
| **Testcontainers** | Бібліотека, яка автоматично піднімає реальні контейнери PostgreSQL і Redis під час запуску .NET-інтеграційних тестів і видаляє їх після завершення. |
| **BOLA / IDOR** | Вразливість безпеки, коли користувач підставляє чужий ID в URL і отримує доступ до чужих даних. |
| **DAST (OWASP ZAP)** | Автоматичне сканування запущеного додатку «ззовні» на типові веб-вразливості та відсутні захисні заголовки. |
| **Core Web Vitals** | Ключові метрики швидкості та стабільності фронтенду (LCP, CLS, TBT/INP), що впливають на UX та ранжування в Google. |
| **RTM (Traceability Matrix)** | Таблиця відповідності, яка доводить, що кожна вимога ТЗ покрита конкретним тест-кейсом та автотестом. |

---

## Нормативний підсумок

Специфікація **TORQ v1.0** визначає цілісну, реалістичну e-commerce платформу на стеку **Next.js + .NET 9 Clean Architecture + PostgreSQL + Redis**, яка:

1. реалізує повний комерційний цикл без зайвої «води»: SSR-каталог → Redis-кешування → Кошик → Ідемпотентний Checkout → Транзакційне списання складу → PDF-інвойс → Outbox Email → Адміністрування;
2. має суворі архітектурні інваріанти безпеки (OWASP API Top 10, RBAC, IDOR-захист), доступності (WCAG 2.2 AA) та технічного SEO (SSR + JSON-LD);
3. включає **9-рівневий контур Quality Engineering** (Unit, Testcontainers Integration, API/Contract/DB/Redis/Email, Hybrid E2E + Chaos, Visual Regression у Docker, Security + OWASP ZAP, Accessibility, k6 + Lighthouse Performance, SEO);
4. розгортається однією командою у повністю ізольованому Docker-середовищі та автоматично публікує інтерактивний **Allure Report** через GitHub Actions на GitHub Pages;
5. підкріплена повним пакетом професійної QA-документації (`/docs`) та контрольованим Fault Injection для демонстрації реальної ефективності тестів.
