-- Create Banners table
CREATE TABLE `Banners` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `Title` VARCHAR(200) NULL,
  `Subtitle` VARCHAR(300) NULL,
  `ImageUrl` VARCHAR(1000) NOT NULL,
  `LinkUrl` VARCHAR(1000) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `StartAt` DATETIME NULL,
  `EndAt` DATETIME NULL,
  `CreatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  CONSTRAINT `PK_Banners` PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Optional index to speed ordering
CREATE INDEX `IX_Banners_SortOrder` ON `Banners` (`SortOrder`);




INSERT INTO `GeneralSettings`
(`Id`, `StoreName`, `Currency`, `Timezone`, `IsMaintenanceMode`, `UpdatedAt`)
VALUES
(1, 'My Store', 'USD', 'UTC', 0, UTC_TIMESTAMP())