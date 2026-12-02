-- Полная очистка схемы public
DROP SCHEMA public CASCADE;
CREATE SCHEMA public;

-- Создание ENUM-типов
CREATE TYPE "enum_Тип_ТМЦ" AS ENUM ('Металлопрокат', 'Строительные материалы', 'Оборудование', 'Продукты', 'Химия');
CREATE TYPE "enum_Статус_работы" AS ENUM ('Работает', 'Уволен');
CREATE TYPE "enum_Форма_собственности" AS ENUM ('ООО', 'АО', 'ПАО', 'ИП', 'ЗАО');
CREATE TYPE "enum_Вид_договора" AS ENUM ('Аренда', 'Хранение', 'Ответственное хранение');
CREATE TYPE "enum_Вид_оплаты" AS ENUM ('Безналичный', 'Наличный');
CREATE TYPE "enum_Вид_мероприятия" AS ENUM ('Прием', 'Перевод', 'Увольнение');

-- 1. Базовые справочники
CREATE TABLE "Город" (
    id SERIAL PRIMARY KEY,
    "Название_города" VARCHAR(50) NOT NULL
);

CREATE TABLE "Улица" (
    id SERIAL PRIMARY KEY,
    "Название_улицы" VARCHAR(50) NOT NULL
);

CREATE TABLE "Банк" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL
);

CREATE TABLE "Единица_измерения" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL,
    "Сокращение" VARCHAR(20) NOT NULL
);

CREATE TABLE "Специальность" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL
);

CREATE TABLE "Квалификация" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL
);

CREATE TABLE "Место_работы" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL
);

CREATE TABLE "Должность" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL,
    "Код_ОКПДТР" VARCHAR(10)
);

CREATE TABLE "Подразделение" (
    id SERIAL PRIMARY KEY,
    "Наименование" VARCHAR(50) NOT NULL
);

-- 2. Основные сущности
CREATE TABLE "ТМЦ" (
    id SERIAL PRIMARY KEY,
    "id_Единица_измерения" INTEGER NOT NULL REFERENCES "Единица_измерения"(id),
    "Наименование_товара" VARCHAR(50) NOT NULL,
    "Тип_ТМЦ" "enum_Тип_ТМЦ",
    "Объем" DOUBLE PRECISION DEFAULT 0
);

CREATE TABLE "Склад" (
    id SERIAL PRIMARY KEY,
    "id_Город" INTEGER NOT NULL REFERENCES "Город"(id),
    "id_Улица" INTEGER NOT NULL REFERENCES "Улица"(id),
    "Наименование_склада" VARCHAR(50) NOT NULL,
    "Общая_площадь" DOUBLE PRECISION NOT NULL,
    "Свободная_площадь" DOUBLE PRECISION NOT NULL,
    "Тип_арендуемого_ТМЦ" VARCHAR(50),
    "Номер_дома" VARCHAR(10)
);

CREATE TABLE "Клиент" (
    id SERIAL PRIMARY KEY,
    "id_Город" INTEGER NOT NULL REFERENCES "Город"(id),
    "id_Улица" INTEGER NOT NULL REFERENCES "Улица"(id),
    "id_Банк" INTEGER NOT NULL REFERENCES "Банк"(id),
    "Наименование_организации" VARCHAR(50) NOT NULL,
    "Форма_собственности" "enum_Форма_собственности",
    "Код_ОКПО" VARCHAR(12),
    "ИНН" VARCHAR(12) NOT NULL,
    "БИК" VARCHAR(9) NOT NULL,
    "Расчетный_счет" VARCHAR(20) NOT NULL,
    "Номер_дома" VARCHAR(10)
);

CREATE TABLE "Сотрудник" (
    id SERIAL PRIMARY KEY,
    "id_Город" INTEGER NOT NULL REFERENCES "Город"(id),
    "id_Улица" INTEGER NOT NULL REFERENCES "Улица"(id),
    "Фамилия" VARCHAR(25) NOT NULL,
    "Имя" VARCHAR(25) NOT NULL,
    "Отчество" VARCHAR(25),
    "Дата_рождения" DATE NOT NULL,
    "Трудовой_стаж" VARCHAR(50),
    "Статус_работы" "enum_Статус_работы",
    "Номер_дома" VARCHAR(10)
);

-- 3. Связи и документы
CREATE TABLE "Запись_в_трудовой_книжке" (
    id SERIAL PRIMARY KEY,
    "id_Сотрудник" INTEGER NOT NULL REFERENCES "Сотрудник"(id),
    "id_Специальность" INTEGER NOT NULL REFERENCES "Специальность"(id),
    "id_Квалификация" INTEGER NOT NULL REFERENCES "Квалификация"(id),
    "id_Место_работы" INTEGER NOT NULL REFERENCES "Место_работы"(id),
    "id_Должность" INTEGER NOT NULL REFERENCES "Должность"(id),
    "id_Подразделение" INTEGER NOT NULL REFERENCES "Подразделение"(id),
    "Вид_мероприятия" "enum_Вид_мероприятия",
    "Дата_мероприятия" DATE,
    "Документ_основание" VARCHAR(25),
    "Номер_документа" VARCHAR(25),
    "Дата_документа" DATE,
    "Причина_прекращения" VARCHAR(25)
);

CREATE TABLE "Договор" (
    id SERIAL PRIMARY KEY,
    "id_Клиент" INTEGER NOT NULL REFERENCES "Клиент"(id),
    "id_Склад" INTEGER REFERENCES "Склад"(id),
    "Номер_договора" VARCHAR(25) NOT NULL,
    "Вид_договора" "enum_Вид_договора",
    "Дата_заключения" DATE NOT NULL,
    "Дата_окончания" DATE, -- Укорочено и исправлено
    "Сумма_договора" DECIMAL(15,2),
    "Арендуемая_площадь" DOUBLE PRECISION,
    "Статус_договора" VARCHAR(25),
    "Лимит_ТМЦ" INTEGER
);

CREATE TABLE "Склад_ТМЦ" (
    id SERIAL PRIMARY KEY,
    "id_Склад" INTEGER NOT NULL REFERENCES "Склад"(id),
    "id_ТМЦ" INTEGER NOT NULL REFERENCES "ТМЦ"(id),
    "Количество" DOUBLE PRECISION NOT NULL
);

CREATE TABLE "Счет_на_оплату" (
    id SERIAL PRIMARY KEY,
    "id_Договор" INTEGER NOT NULL REFERENCES "Договор"(id),
    "Номер_счета" VARCHAR(25) NOT NULL,
    "Дата_выписки" DATE NOT NULL,
    "Сумма_к_оплате" DECIMAL(15,2) NOT NULL,
    "Вид_оплаты" "enum_Вид_оплаты",
    "Условие_оплаты" VARCHAR(25),
    "Статус_оплаты" VARCHAR(25),
    "Дата_оплаты" DATE
);

CREATE TABLE "Приходная_накладная" (
    id SERIAL PRIMARY KEY,
    "id_Клиент" INTEGER NOT NULL REFERENCES "Клиент"(id),
    "id_Сотрудник" INTEGER NOT NULL REFERENCES "Сотрудник"(id),
    "id_Склад" INTEGER NOT NULL REFERENCES "Склад"(id),
    "Номер_накладной" VARCHAR(25) NOT NULL,
    "Дата_поступления" DATE NOT NULL,
    "Оператор" VARCHAR(25)
);

CREATE TABLE "Расходная_накладная" (
    id SERIAL PRIMARY KEY,
    "id_Клиент" INTEGER NOT NULL REFERENCES "Клиент"(id),
    "id_Сотрудник" INTEGER NOT NULL REFERENCES "Сотрудник"(id),
    "id_Склад" INTEGER NOT NULL REFERENCES "Склад"(id),
    "Номер_накладной" VARCHAR(25) NOT NULL,
    "Дата_оформления" DATE NOT NULL,
    "Дата_выдачи" DATE
);

CREATE TABLE "Позиция_товара_в_накладной" (
    id SERIAL PRIMARY KEY,
    "id_Приходная_накладная" INTEGER REFERENCES "Приходная_накладная"(id),
    "id_Расходная_накладная" INTEGER REFERENCES "Расходная_накладная"(id),
    "id_ТМЦ" INTEGER NOT NULL REFERENCES "ТМЦ"(id),
    "Стоимость_за_единицу" DECIMAL(15,2) NOT NULL,
    "Сумма_НДС" DECIMAL(15,2),
    "Общая_сумма" DECIMAL(15,2) NOT NULL
);