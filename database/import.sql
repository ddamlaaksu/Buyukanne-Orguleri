
\set ON_ERROR_STOP on

BEGIN;

-- Eski örnek kategorileri pasif hale getir
UPDATE "Categories"
SET "IsActive" = false
WHERE "Id" IN (1, 2, 3);

-- Eski örnek ürünleri pasif hale getir
UPDATE "Products"
SET "IsActive" = false
WHERE "Id" IN (1, 2, 3);

-- Gerçek kategorileri yükle
\copy "Categories" ("Id", "Name", "Description", "IsActive") FROM '/tmp/categories.csv' WITH (FORMAT csv, HEADER true, ENCODING 'UTF8')

-- Gerçek ürünleri yükle
\copy "Products" ("Id", "Name", "Description", "Price", "Stock", "ImageUrl", "CategoryId", "IsActive", "CreatedAt") FROM '/tmp/products.csv' WITH (FORMAT csv, HEADER true, ENCODING 'UTF8')

-- Otomatik kategori numaralarını güncelle
SELECT setval(
    pg_get_serial_sequence('"Categories"', 'Id'),
    (SELECT MAX("Id") FROM "Categories")
);

-- Otomatik ürün numaralarını güncelle
SELECT setval(
    pg_get_serial_sequence('"Products"', 'Id'),
    (SELECT MAX("Id") FROM "Products")
);

COMMIT;
