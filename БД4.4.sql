CREATE OR REPLACE FUNCTION trg_func_update_warehouse_space()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE "Склад"
    SET "Свободная_площадь" = "Свободная_площадь" - NEW."Арендуемая_площадь"
    WHERE id = NEW."id_Склад";

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_update_warehouse_space ON "Договор";

CREATE TRIGGER trg_update_warehouse_space
AFTER INSERT ON "Договор"
FOR EACH ROW
EXECUTE FUNCTION trg_func_update_warehouse_space();

SELECT id, "Наименование_склада", "Общая_площадь", "Свободная_площадь"
FROM "Склад"
WHERE id = 3;

INSERT INTO "Договор" (
    "id_Клиент", "id_Склад", "Номер_договора", "Вид_договора",
    "Дата_заключения", "Дата_окончания", "Сумма_договора",
    "Арендуемая_площадь", "Статус_договора", "Лимит_ТМЦ"
)
VALUES (
    1, 3, 'Д-999/26', 'Аренда',
    CURRENT_DATE, CURRENT_DATE + INTERVAL '1 year', 50000.00,
    70.0, 'Активен', 100
);

SELECT id, "Наименование_склада", "Общая_площадь", "Свободная_площадь"
FROM "Склад"
WHERE id = 3;