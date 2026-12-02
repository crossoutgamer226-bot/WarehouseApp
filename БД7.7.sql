-- Удаляем дубликаты городов (оставляем только первый с минимальным id)
DELETE FROM public."Город"
WHERE id NOT IN (
    SELECT MIN(id) 
    FROM public."Город" 
    GROUP BY "Название_города"
);