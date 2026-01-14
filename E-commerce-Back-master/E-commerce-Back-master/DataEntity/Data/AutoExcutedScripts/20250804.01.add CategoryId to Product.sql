 
ALTER TABLE `Product`
ADD COLUMN `CategoryId` INT NULL;

 
ALTER TABLE `Product`
ADD CONSTRAINT `FK_Product_Category`
FOREIGN KEY (`CategoryId`) REFERENCES `Category`(`Id`)
ON DELETE SET NULL;

 
DROP TABLE IF EXISTS `ProductCategory`;
