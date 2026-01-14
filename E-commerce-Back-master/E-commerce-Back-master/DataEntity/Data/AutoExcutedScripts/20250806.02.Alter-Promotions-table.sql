ALTER TABLE `Promotions`
ADD COLUMN `DiscountPercentage` DECIMAL(5,2) NULL COMMENT 'Discount percentage applied to linked products',
ADD COLUMN `DiscountAmount` DECIMAL(18,2) NULL COMMENT 'Fixed discount amount applied to linked products';


ALTER TABLE `Product`
ADD COLUMN `PromotionId` INT NULL COMMENT 'Related promotion for the product';

ALTER TABLE `Product`
ADD CONSTRAINT `FK_Products_Promotions`
FOREIGN KEY (`PromotionId`) REFERENCES `Promotions`(`Id`) ON DELETE SET NULL;
