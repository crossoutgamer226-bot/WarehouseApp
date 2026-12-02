-- Пример для договоров и клиентов
ALTER TABLE "Договор" DROP CONSTRAINT IF EXISTS "Договор_id_Клиент_fkey";
ALTER TABLE "Договор" 
ADD CONSTRAINT "Договор_id_Клиент_fkey" 
FOREIGN KEY ("id_Клиент") 
REFERENCES "Клиент"(id) 
ON DELETE CASCADE;

-- То же самое для позиций в накладных и накладных (при необходимости)
ALTER TABLE "Позиция_товара_в_накладной" DROP CONSTRAINT IF EXISTS "Позиция_товара_в_накладной_id_Приходная_накладная_fkey";
ALTER TABLE "Позиция_товара_в_накладной" 
ADD CONSTRAINT "Позиция_товара_в_накладной_id_Приходная_накладная_fkey" 
FOREIGN KEY ("id_Приходная_накладная") 
REFERENCES "Приходная_накладная"(id) 
ON DELETE CASCADE;