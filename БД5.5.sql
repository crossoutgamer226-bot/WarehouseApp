-- =========================================================================
-- 1. СОЗДАНИЕ ТАБЛИЦЫ app_users (для авторизации в WPF-приложении)
-- =========================================================================
CREATE TABLE IF NOT EXISTS app_users (
    user_id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role_name VARCHAR(50) NOT NULL
);

-- =========================================================================
-- 2. СОЗДАНИЕ ФУНКЦИОНАЛЬНЫХ РОЛЕЙ И ПОЛЬЗОВАТЕЛЕЙ В СУБД
-- =========================================================================

-- Пароль: owner_pass_123
CREATE ROLE "Владелец_Организации" LOGIN PASSWORD 'owner_pass_123';

-- Пароль: store_pass_123
CREATE ROLE "Кладовщик" LOGIN PASSWORD 'store_pass_123';

-- Пароль: manager_pass_123
CREATE ROLE "Менеждер_по_аренде" LOGIN PASSWORD 'manager_pass_123';

-- Пароль: operator_pass_123
CREATE ROLE "Оператор_склада" LOGIN PASSWORD 'operator_pass_123';

-- Пароль: readonly_pass_123
CREATE ROLE "Стандартный_пользователь" LOGIN PASSWORD 'readonly_pass_123';

-- Пароль: super_pass_123
CREATE ROLE "Супперпользователь_системы" SUPERUSER LOGIN PASSWORD 'super_pass_123';

-- =========================================================================
-- 3. НАСТРОЙКА ПРИВИЛЕГИЙ ДОСТУПА (DCL)
-- =========================================================================

-- Полный доступ для владельца организации
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO "Владелец_Организации";
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO "Владелец_Организации";

-- Права для кладовщика (склады, ТМЦ, накладные)
GRANT SELECT, INSERT, UPDATE, DELETE ON 
    "Склад", "ТМЦ", "Склад_ТМЦ", 
    "Приходная_накладная", "Расходная_накладная", "Позиция_товара_в_накладной" 
    TO "Кладовщик";
GRANT SELECT ON ALL TABLES IN SCHEMA public TO "Кладовщик";

-- Права для менеджера по аренде (клиенты, договоры, счета, ТМЦ)
GRANT SELECT, INSERT, UPDATE, DELETE ON 
    "Клиент", "Договор", "Счет_на_оплату", "ТМЦ" 
    TO "Менеждер_по_аренде";
GRANT SELECT ON ALL TABLES IN SCHEMA public TO "Менеждер_по_аренде";

-- Права для оператора склада (работа с накладными, просмотр ТМЦ и складов)
GRANT SELECT ON "ТМЦ", "Склад", "Склад_ТМЦ" TO "Оператор_склада";
GRANT SELECT, INSERT, UPDATE, DELETE ON 
    "Приходная_накладная", "Расходная_накладная", "Позиция_товара_в_накладной" 
    TO "Оператор_склада";

-- Права для стандартного пользователя (только чтение)
GRANT CONNECT ON DATABASE "WarehouseDB" TO "Стандартный_пользователь";
GRANT USAGE ON SCHEMA public TO "Стандартный_пользователь";
GRANT SELECT ON ALL TABLES IN SCHEMA public TO "Стандартный_пользователь";

-- =========================================================================
-- 4. РЕГИСТРАЦИЯ ПОЛЬЗОВАТЕЛЕЙ В ТАБЛИЦЕ app_users
-- =========================================================================
-- Пароли в столбце password_hash захешированы в формате MD5:
-- 1. owner_user -> owner_pass_123 (MD5: 976f01d7724257de6ac017214d25a5fa)
-- 2. petr_storekeeper -> store_pass_123 (MD5: 98254aa3fa0a013f7dca2ff140899372)
-- 3. alex_manager -> manager_pass_123 (MD5: a98683a19ba9c7010aa31d0d00768423)
-- 4. sergey_operator -> operator_pass_123 (MD5: d509d8be03b27682aa26b1bb7a7ff1ad)
-- 5. guest_user -> readonly_pass_123 (MD5: 65716072f106125a506a38c7b15917c1)
-- 6. super_admin -> super_pass_123 (MD5: 71c1e76188a547dbf81468725bc1ca9d)

INSERT INTO app_users (user_id, username, password_hash, role_name) VALUES
(101, 'owner_user', '976f01d7724257de6ac017214d25a5fa', 'Владелец_Организации'),
(102, 'petr_storekeeper', '98254aa3fa0a013f7dca2ff140899372', 'Кладовщик'),
(103, 'alex_manager', 'a98683a19ba9c7010aa31d0d00768423', 'Менеждер_по_аренде'),
(104, 'sergey_operator', 'd509d8be03b27682aa26b1bb7a7ff1ad', 'Оператор_склада'),
(105, 'guest_user', '65716072f106125a506a38c7b15917c1', 'Стандартный_пользователь'),
(106, 'super_admin', '71c1e76188a547dbf81468725bc1ca9d', 'Супперпользователь_системы')
ON CONFLICT (user_id) DO NOTHING;