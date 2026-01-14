-- Create GeneralSettings table (singleton row with Id = 1)
CREATE TABLE `GeneralSettings` (
    `Id` INT NOT NULL,
    `StoreName` VARCHAR(200) NOT NULL,
    `Currency` VARCHAR(10) NOT NULL DEFAULT 'USD',
    `Timezone` VARCHAR(100) NOT NULL DEFAULT 'UTC',

    `Slogan` VARCHAR(200) NULL,
    `ContactEmail` VARCHAR(200) NULL,
    `ContactPhone` VARCHAR(50) NULL,
    `Address` VARCHAR(500) NULL,

    `LogoUrl` VARCHAR(1000) NULL,
    `IsMaintenanceMode` TINYINT(1) NOT NULL DEFAULT 0,

    `MetaTitle` VARCHAR(70) NULL,
    `MetaDescription` VARCHAR(160) NULL,
    `SupportEmail` VARCHAR(200) NULL,
    `SupportPhone` VARCHAR(50) NULL,

    `UpdatedAt` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT `PK_GeneralSettings` PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

 

