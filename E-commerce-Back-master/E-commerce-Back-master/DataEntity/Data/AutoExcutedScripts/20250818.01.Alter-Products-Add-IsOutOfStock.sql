ALTER TABLE `Product`
ADD COLUMN `IsOutOfStock` TINYINT(1) NOT NULL DEFAULT 0 COMMENT 'Indicates if the product is out of stock';
