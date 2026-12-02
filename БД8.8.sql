-- 1. Создаем универсальную функцию пересчета сиквенса
CREATE OR REPLACE FUNCTION reset_sequence_func()
RETURNS TRIGGER AS $$
DECLARE
    max_id INT;
    seq_name TEXT;
    table_name TEXT;
BEGIN
    table_name := TG_TABLE_NAME;
    EXECUTE format('SELECT COALESCE(MAX(id), 0) FROM %I', table_name) INTO max_id;
    seq_name := table_name || '_id_seq';
    EXECUTE format('ALTER SEQUENCE %I RESTART WITH %s', seq_name, max_id + 1);
    RETURN OLD;
END;
$$ LANGUAGE plpgsql;

-- 2. Создаем триггеры для каждой таблицы вашей базы данных

-- Банк
DROP TRIGGER IF EXISTS trg_reset_seq_bank ON "Банк";
CREATE TRIGGER trg_reset_seq_bank AFTER DELETE ON "Банк" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Город
DROP TRIGGER IF EXISTS trg_reset_seq_gorod ON "Город";
CREATE TRIGGER trg_reset_seq_gorod AFTER DELETE ON "Город" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Договор
DROP TRIGGER IF EXISTS trg_reset_seq_dogovor ON "Договор";
CREATE TRIGGER trg_reset_seq_dogovor AFTER DELETE ON "Договор" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Должность
DROP TRIGGER IF EXISTS trg_reset_seq_dolzhnost ON "Должность";
CREATE TRIGGER trg_reset_seq_dolzhnost AFTER DELETE ON "Должность" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Единица_измерения
DROP TRIGGER IF EXISTS trg_reset_seq_ed_izm ON "Единица_измерения";
CREATE TRIGGER trg_reset_seq_ed_izm AFTER DELETE ON "Единица_измерения" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Запись_в_трудовой_книжке
DROP TRIGGER IF EXISTS trg_reset_seq_trudknizh ON "Запись_в_трудовой_книжке";
CREATE TRIGGER trg_reset_seq_trudknizh AFTER DELETE ON "Запись_в_трудовой_книжке" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Квалификация
DROP TRIGGER IF EXISTS trg_reset_seq_kval ON "Квалификация";
CREATE TRIGGER trg_reset_seq_kval AFTER DELETE ON "Квалификация" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Клиент
DROP TRIGGER IF EXISTS trg_reset_seq_client ON "Клиент";
CREATE TRIGGER trg_reset_seq_client AFTER DELETE ON "Клиент" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Место_работы
DROP TRIGGER IF EXISTS trg_reset_seq_mesto_raboty ON "Место_работы";
CREATE TRIGGER trg_reset_seq_mesto_raboty AFTER DELETE ON "Место_работы" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Подразделение
DROP TRIGGER IF EXISTS trg_reset_seq_podrazdelenie ON "Подразделение";
CREATE TRIGGER trg_reset_seq_podrazdelenie AFTER DELETE ON "Подразделение" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Позиция_товара_в_накладной
DROP TRIGGER IF EXISTS trg_reset_seq_poz_tov ON "Позиция_товара_в_накладной";
CREATE TRIGGER trg_reset_seq_poz_tov AFTER DELETE ON "Позиция_товара_в_накладной" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Приходная_накладная
DROP TRIGGER IF EXISTS trg_reset_seq_prihod_nakl ON "Приходная_накладная";
CREATE TRIGGER trg_reset_seq_prihod_nakl AFTER DELETE ON "Приходная_накладная" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Расходная_накладная
DROP TRIGGER IF EXISTS trg_reset_seq_rashod_nakl ON "Расходная_накладная";
CREATE TRIGGER trg_reset_seq_rashod_nakl AFTER DELETE ON "Расходная_накладная" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Склад
DROP TRIGGER IF EXISTS trg_reset_seq_sklad ON "Склад";
CREATE TRIGGER trg_reset_seq_sklad AFTER DELETE ON "Склад" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Склад_ТМЦ
DROP TRIGGER IF EXISTS trg_reset_seq_sklad_tmc ON "Склад_ТМЦ";
CREATE TRIGGER trg_reset_seq_sklad_tmc AFTER DELETE ON "Склад_ТМЦ" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Сотрудник
DROP TRIGGER IF EXISTS trg_reset_seq_employee ON "Сотрудник";
CREATE TRIGGER trg_reset_seq_employee AFTER DELETE ON "Сотрудник" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Специальность
DROP TRIGGER IF EXISTS trg_reset_seq_specialty ON "Специальность";
CREATE TRIGGER trg_reset_seq_specialty AFTER DELETE ON "Специальность" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Счет_на_оплату
DROP TRIGGER IF EXISTS trg_reset_seq_schet ON "Счет_на_оплату";
CREATE TRIGGER trg_reset_seq_schet AFTER DELETE ON "Счет_на_оплату" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- ТМЦ
DROP TRIGGER IF EXISTS trg_reset_seq_tmc ON "ТМЦ";
CREATE TRIGGER trg_reset_seq_tmc AFTER DELETE ON "ТМЦ" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();

-- Улица
DROP TRIGGER IF EXISTS trg_reset_seq_ulitsa ON "Улица";
CREATE TRIGGER trg_reset_seq_ulitsa AFTER DELETE ON "Улица" FOR EACH ROW EXECUTE FUNCTION reset_sequence_func();