-- MySQL dump 10.13  Distrib 8.0.42, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: ecommerce
-- ------------------------------------------------------
-- Server version	8.0.42

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `__efmigrationshistory`
--

DROP TABLE IF EXISTS `__efmigrationshistory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `__efmigrationshistory`
--

LOCK TABLES `__efmigrationshistory` WRITE;
/*!40000 ALTER TABLE `__efmigrationshistory` DISABLE KEYS */;
/*!40000 ALTER TABLE `__efmigrationshistory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `advertisements`
--

DROP TABLE IF EXISTS `advertisements`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `advertisements` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `ImageUrl` varchar(500) NOT NULL,
  `ImageAltText` varchar(255) DEFAULT NULL,
  `Label` varchar(100) DEFAULT NULL,
  `TitleText` varchar(255) DEFAULT NULL,
  `SubText` varchar(500) DEFAULT NULL,
  `ButtonText` varchar(100) DEFAULT NULL,
  `ButtonUrl` varchar(500) DEFAULT NULL,
  `DisplayOrder` int NOT NULL,
  `IsActive` tinyint(1) NOT NULL,
  `CreatedBy` varchar(255) DEFAULT NULL,
  `CreatedAt` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3),
  `UpdatedAt` datetime(3) NOT NULL DEFAULT CURRENT_TIMESTAMP(3) ON UPDATE CURRENT_TIMESTAMP(3),
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `advertisements`
--

LOCK TABLES `advertisements` WRITE;
/*!40000 ALTER TABLE `advertisements` DISABLE KEYS */;
INSERT INTO `advertisements` VALUES (1,'veniam','dolor fugiat elit irure occaecat','nisi Ut','nulla magna in Duis labore','proident mollit in laborum minim','amet','nostrud fugiat anim',-17211769,0,'test','0001-01-01 00:00:00.000','2025-07-22 14:30:48.794'),(2,'veniam','dolor fugiat elit irure occaecat','nisi Ut','nulla magna in Duis labore','proident mollit in laborum minim','amet','nostrud fugiat anim',-17211769,0,'test','0001-01-01 00:00:00.000','2025-07-22 14:34:49.625'),(3,'https://example.com/img.jpg','promo','NEW2!','Big Sale','Up to 50%','Shop Now','https://yourstore.com',1,1,'test','0001-01-01 00:00:00.000','0001-01-01 00:00:00.000');
/*!40000 ALTER TABLE `advertisements` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroleclaims`
--

DROP TABLE IF EXISTS `aspnetroleclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroleclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `RoleId` varchar(450) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroleclaims`
--

LOCK TABLES `aspnetroleclaims` WRITE;
/*!40000 ALTER TABLE `aspnetroleclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetroleclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetroles`
--

DROP TABLE IF EXISTS `aspnetroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetroles` (
  `Id` varchar(450) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetroles`
--

LOCK TABLES `aspnetroles` WRITE;
/*!40000 ALTER TABLE `aspnetroles` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserclaims`
--

DROP TABLE IF EXISTS `aspnetuserclaims`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserclaims` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(450) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserclaims`
--

LOCK TABLES `aspnetuserclaims` WRITE;
/*!40000 ALTER TABLE `aspnetuserclaims` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserclaims` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserlogins`
--

DROP TABLE IF EXISTS `aspnetuserlogins`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(128) NOT NULL,
  `ProviderKey` varchar(128) NOT NULL,
  `ProviderDisplayName` longtext,
  `UserId` varchar(450) NOT NULL,
  PRIMARY KEY (`LoginProvider`,`ProviderKey`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserlogins`
--

LOCK TABLES `aspnetuserlogins` WRITE;
/*!40000 ALTER TABLE `aspnetuserlogins` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserlogins` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetuserroles`
--

DROP TABLE IF EXISTS `aspnetuserroles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetuserroles` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(450) NOT NULL,
  `RoleId` varchar(450) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetuserroles`
--

LOCK TABLES `aspnetuserroles` WRITE;
/*!40000 ALTER TABLE `aspnetuserroles` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetuserroles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusers`
--

DROP TABLE IF EXISTS `aspnetusers`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusers` (
  `Id` varchar(450) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext,
  `SecurityStamp` longtext,
  `ConcurrencyStamp` longtext,
  `PhoneNumber` longtext,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusers`
--

LOCK TABLES `aspnetusers` WRITE;
/*!40000 ALTER TABLE `aspnetusers` DISABLE KEYS */;
INSERT INTO `aspnetusers` VALUES ('01b25107-1526-41fc-a0ec-9c949941899f','ahmad@gmail.com','AHMAD@GMAIL.COM','ahmad@gmail.com','AHMAD@GMAIL.COM',0,'AQAAAAIAAYagAAAAEGr44SRvcPic/uDIx1eaEZdj2FBLYo5UrvtbpSd3chfcxg6Z0HXgetuth6960bFabg==','6JFRIASIR565GYP4NTAKDYFE6UVPWNZ7','ebc227c0-8738-4cc6-920f-b08d4eb8f55a',NULL,0,0,NULL,1,0),('07459af8-56c5-4a64-ac6f-61dd15ff2e66','mhmadawawdy5151@gmail.com','MHMADAWAWDY5151@GMAIL.COM','mhmadawawdy5151@gmail.com','MHMADAWAWDY5151@GMAIL.COM',0,'AQAAAAIAAYagAAAAEK//AwciV7YG3I0Uul+KvUMHknULa/8mAkdZUTrDsUDaTKoUkPqCeWHHmQgaoIH0ZQ==','PI4ZWEJMSB45QZCMRFAUURWHMO3ZQZ3W','40cc11af-f60b-41ef-9058-5aded4978d39',NULL,0,0,NULL,1,0),('1a0a3cd8-6bb4-419b-885d-c517fb31dd0c','mhmadawawdy51@outlook.com','MHMADAWAWDY51@OUTLOOK.COM','mhmadawawdy51@outlook.com','MHMADAWAWDY51@OUTLOOK.COM',0,'AQAAAAIAAYagAAAAEJJjYVJpvkrKEUoedso0stUi2PEbMzf3QthTZimB1X2DDUlkF+qz7sif8Uhlt+t2Lw==','3C3OGBW7WBDCND3HMP5CRUURM3WJW6HN','98dbc7ca-5909-4f86-8f49-1914a66620ee',NULL,0,0,NULL,1,0),('3eb09b73-f5c0-4908-a1be-be2317e03ebf','wafa.horani@iih.digital','WAFA.HORANI@IIH.DIGITAL','wafa.horani@iih.digital','WAFA.HORANI@IIH.DIGITAL',0,'AQAAAAIAAYagAAAAEKNgvKvwtmq9kzI1jzei5JqgsHatEDjjOpd+BflXW+YAunleNijdaRPiCR1nRcimlQ==','DIMDUW2RJ74UVZQKQ763PLSJUEV46TCJ','8c808a05-39c7-4d4c-9e52-0f67b0991972',NULL,0,0,NULL,1,0),('4145ce38-2860-44d3-8396-e109244a16f7','test@example.com','TEST@EXAMPLE.COM','test@example.com','TEST@EXAMPLE.COM',1,'AQAAAAIAAYagAAAAEOQf/re8/BS5U+LJkHZ5c++UndQjghurr6wRf44OPoM7yrkraUWA3hFW2/cIlznpTA==','W7DGCUHHYJWNDWJBGE7BB7WPPOFC4S35','5ff36b03-6fe2-4c93-ae83-72445d279845',NULL,0,0,NULL,1,0),('520d916d-77d8-497f-9844-a68bbd175309','mhmad@gmail.com','MHMAD@GMAIL.COM','mhmad@gmail.com','MHMAD@GMAIL.COM',0,'AQAAAAIAAYagAAAAEAXOSCbILbBejRgOWFNHzUpf+ohjClqdHIZAo5/s2iK40qcLUKjRiyN0RxSX5Ex/Ug==','WXYIHSDKIQFF5RM7DL5X5IMBXWOKU5XY','66947a78-7a1e-4b10-85d0-31aa825cce8d',NULL,0,0,NULL,1,0),('5ac14b45-7657-48e7-9c41-d6263d904671','mohamad.awawdeh@iih.digital','MOHAMAD.AWAWDEH@IIH.DIGITAL','mohamad.awawdeh@iih.digital','MOHAMAD.AWAWDEH@IIH.DIGITAL',0,'AQAAAAIAAYagAAAAEC2RcSOQOdGD+ulqsffDoBq3I629N1ENLSGtIOEV/2r+bhUOp+oQT1rO2KTRHrzUbg==','4ZPTEWRGTIG5FRQ745MR3C5LMWVKELRA','5406170c-1e7c-4339-8be9-d362131c0990',NULL,0,0,NULL,1,0),('5d663c02-e224-41ae-845d-93126a2a2908','awawdehmhmad2020@gmail.com','AWAWDEHMHMAD2020@GMAIL.COM','awawdehmhmad2020@gmail.com','AWAWDEHMHMAD2020@GMAIL.COM',0,'AQAAAAIAAYagAAAAEId0RcXm8KTqU43/qzvisQZg9bM8BQRbmJL5KzL9uNmXpKCZvCtKXb8XcmvLToHZgg==','WRQTFIPJGB5F7Z7ZTKA733OMNJUTYLXC','3f903625-ae42-4812-bbea-d30101a81c78',NULL,0,0,NULL,1,0),('84ff901b-bac6-40f2-a142-83349cbd35c6','waseemsabra2@gmail.com','WASEEMSABRA2@GMAIL.COM','waseemsabra2@gmail.com','WASEEMSABRA2@GMAIL.COM',1,'AQAAAAIAAYagAAAAEJhW3Oe5yt99/h2Y9QXSUF5TPkPRTVOm8KuzxzdS8kJinMT+ieShvunymAW5PHbGMQ==','COMFTA4IZQZMWK5GWE7FOIYNC4MJ2ZNP','3afe557e-56de-4b01-b8cd-b40139064ca7',NULL,0,0,NULL,1,0),('8646f3d8-4a0b-49c0-b42e-89df1c66fd64','nuha.thaher@iih.digital','NUHA.THAHER@IIH.DIGITAL','nuha.thaher@iih.digital','NUHA.THAHER@IIH.DIGITAL',1,'AQAAAAIAAYagAAAAEA99DN/CUGKB/m5rdduFv7xlQVxjQTikPCQTxceu7M7llEsqTEtQ/aTRXJ9VEOvvvg==','KFGYOJQBBXAZPDCVQ5I5OI76O2SM7Z5R','7c994a2a-e755-4018-afad-a6e599f15244',NULL,0,0,NULL,1,0),('8c3c38bb-1013-432d-9c5b-becb33f2a3c7','cegevob314@inkight.com','CEGEVOB314@INKIGHT.COM','cegevob314@inkight.com','CEGEVOB314@INKIGHT.COM',1,'AQAAAAIAAYagAAAAEPlC94bsjZJS5KxQdxI27LwNchHsXe3bgzsY9ukyqZ1n6OymHd8NZO4MFdNWdK9x6g==','KDHOLP4TOQMEQWYMYK7PVSLK2AGHB73D','eb1108d7-7caf-4b1c-ba72-50b684f0aa66',NULL,0,0,NULL,1,0),('9988debf-6495-4fec-a941-db0741988898','ameer1yaish1@hotmail.com','AMEER1YAISH1@HOTMAIL.COM','ameer1yaish1@hotmail.com','AMEER1YAISH1@HOTMAIL.COM',0,'AQAAAAIAAYagAAAAEAcelTTk0U2RQysUMAAkKN3V7HlooPygEc1xo2NR4DKQRwLNxf/SObn2MYlROpmeOA==','WWJC5G66URVXFBTLRML5N6LFSGBVJO73','0ec8971e-5137-48bc-94f8-5a6e8e5a38f5',NULL,0,0,NULL,1,0),('a0f71f1a-5fcf-492e-882e-f672473bd431','malakmousa9512gmail.com','MALAKMOUSA9512GMAIL.COM','malakmousa9512gmail.com','MALAKMOUSA9512GMAIL.COM',0,'AQAAAAIAAYagAAAAEI4cAqoEt2fM0Pg3dWExsEbEHL8H9iVrtLrWM7cYxzv+mRig02WMJT7jbSD5XTqPcA==','G2WYMEV6B7CB2K3NTTE5MFFAP46ZJS4O','e31f8020-8171-4543-af6a-56a8c2722c7f',NULL,0,0,NULL,1,0),('a4964d9c-8628-40c8-bba7-0eb810669d68','ameer1@gmail.com','AMEER1@GMAIL.COM','ameer1@gmail.com','AMEER1@GMAIL.COM',0,'AQAAAAIAAYagAAAAEIh+6Uvhs7s00zKBXBP8y9arDL6D7FElM5PcD+ZjILi3KB7+9+nQs5+1BUPwGEb/nw==','XE3RNKR67Y5KQFGT565ZXZ5TTDRKXHRZ','59c7ac4e-8914-4515-b4fe-3a0ced8c5cb3',NULL,0,0,NULL,1,0),('a943d5d3-e0ba-4716-aec4-9de9a3d4e7cd','ayham.1398@gmail.com','AYHAM.1398@GMAIL.COM','ayham.1398@gmail.com','AYHAM.1398@GMAIL.COM',0,'AQAAAAIAAYagAAAAEBfqUilg73FbmAiZi7kknA7Db0pz1glml7ksbevA7+CIL3dMk1PhuqOXotKfq4bF7g==','HNFRHN35QNDODJM4AD5GGKCY5T5HFGMS','5b060868-7bc0-44d2-b5b1-8f1aee358531',NULL,0,0,NULL,1,0),('ac77c5da-36b2-4e77-bd8c-f07c812ede59','mhmadawawdy51@gmail.com','MHMADAWAWDY51@GMAIL.COM','mhmadawawdy51@gmail.com','MHMADAWAWDY51@GMAIL.COM',0,'AQAAAAIAAYagAAAAEMq9PRiQ+ORrz/+kvwGjCE1jBp9V9eyAxpXT6HM3zKuiTxVJLu+EVeYR/q4G6Hu9yw==','HA6AB45VH22352VUOXAWUPRHCCDS3NDS','ee2b1d8b-e915-460e-81a1-9929e4d33983',NULL,0,0,NULL,1,0),('d11b6632-b971-4265-ad70-7890e8aea0f8','mohamaddardasawawdy2020@gmail.com','MOHAMADDARDASAWAWDY2020@GMAIL.COM','mohamaddardasawawdy2020@gmail.com','MOHAMADDARDASAWAWDY2020@GMAIL.COM',0,'AQAAAAIAAYagAAAAEPZD29YNsVm9wY50fWhMzFmwgsRoxmY1e62oHzqBLMJyZ5iJCXVDbUxjkCf2EQwo8Q==','7IA2RB4KDVZDWEQCTLS4RNCBWJU23XBK','b55f3880-07ab-4eac-b2cd-325532c3e895',NULL,0,0,NULL,1,0),('d524a337-71c9-4e77-9b15-b2bd448d4b29','yousefibrahim@gmail.com','YOUSEFIBRAHIM@GMAIL.COM','yousefibrahim@gmail.com','YOUSEFIBRAHIM@GMAIL.COM',0,'AQAAAAIAAYagAAAAEN04OLYi9OtX3oiWUyp8SMzT7ZdpOdWqhcQHOjT4okBahBlaMRsVmE1TA7EHiwkRVQ==','JGBXP23ZAEJXWHM2CS5ZF7DN6BXZXQL3','867ccd37-e5f3-4868-b59f-f1f5b71c9865',NULL,0,0,NULL,1,0),('d6ba6fd8-ba81-4336-bc1d-8848334429dd','malakahmad22@gmail.com','MALAKAHMAD22@GMAIL.COM','malakahmad22@gmail.com','MALAKAHMAD22@GMAIL.COM',0,'AQAAAAIAAYagAAAAEN+iFEyV8m7+u9Z1Po21vkne8CCx4oyzlFXjMy4DW6SbhU7z8ICzmalcQcLp9IhmBA==','PBV2VHNVY7PZNRBGI3HSEIIJEPAKR2YZ','b63fd19f-0c8a-41cd-a6dd-4a67121c9556',NULL,0,0,NULL,1,0),('e6a9434c-fe17-4a52-abd1-d56eea676fe2','mahmoud@gmail.com','MAHMOUD@GMAIL.COM','mahmoud@gmail.com','MAHMOUD@GMAIL.COM',0,'AQAAAAIAAYagAAAAENILLXtIlDC8oPH9nheIaBSDgOVy/y1mA7Kz/knGWhjCb6vY4rr9H44CCNgVTCdBjw==','LEKPT3A4HZTW5JWDFRK32SMWRLVBPMEY','1da95828-95c7-41a4-a9de-7e51f4312052',NULL,0,0,NULL,1,0),('eaa3c05d-0efe-4bc3-a9f4-623b9a24dcf9','ahmad.thaher2003@gmail.com','AHMAD.THAHER2003@GMAIL.COM','ahmad.thaher2003@gmail.com','AHMAD.THAHER2003@GMAIL.COM',0,'AQAAAAIAAYagAAAAEC0hL/URD5Mj3eZH9hmC1OR6LH8GVmWgXf4cK/E4QNmwUBzztc5XSO26xeWWIuGxTw==','GACPWBEFFK3UVEPWHPPLUK37TPZVXYEI','4c3328ba-26c6-47e4-af42-271ec29b7377',NULL,0,0,NULL,1,0);
/*!40000 ALTER TABLE `aspnetusers` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `aspnetusertokens`
--

DROP TABLE IF EXISTS `aspnetusertokens`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(450) NOT NULL,
  `LoginProvider` varchar(128) NOT NULL,
  `Name` varchar(128) NOT NULL,
  `Value` longtext,
  PRIMARY KEY (`UserId`,`LoginProvider`,`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aspnetusertokens`
--

LOCK TABLES `aspnetusertokens` WRITE;
/*!40000 ALTER TABLE `aspnetusertokens` DISABLE KEYS */;
/*!40000 ALTER TABLE `aspnetusertokens` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `auditlogs`
--

DROP TABLE IF EXISTS `auditlogs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `auditlogs` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Action` varchar(200) NOT NULL,
  `Controller` varchar(200) NOT NULL,
  `IpAddress` varchar(200) NOT NULL,
  `Description` longtext,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `RequestDetails` longtext,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `auditlogs`
--

LOCK TABLES `auditlogs` WRITE;
/*!40000 ALTER TABLE `auditlogs` DISABLE KEYS */;
/*!40000 ALTER TABLE `auditlogs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `brand`
--

DROP TABLE IF EXISTS `brand`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `brand` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(256) NOT NULL,
  `Logo` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `CreatedAt` datetime(3) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `brand`
--

LOCK TABLES `brand` WRITE;
/*!40000 ALTER TABLE `brand` DISABLE KEYS */;
INSERT INTO `brand` VALUES (1,'Nike','https://example.com/logo.png',1,'System','2025-07-22 19:51:08.000');
/*!40000 ALTER TABLE `brand` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `category`
--

DROP TABLE IF EXISTS `category`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `category` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(255) NOT NULL,
  `Image` varchar(500) DEFAULT NULL,
  `ParentId` int DEFAULT NULL,
  `Status` tinyint(1) NOT NULL,
  `CreatedAt` datetime(3) NOT NULL,
  `UpdatedAt` datetime(3) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_CategoryCategory` (`ParentId`),
  CONSTRAINT `FK_CategoryCategory` FOREIGN KEY (`ParentId`) REFERENCES `category` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `category`
--

LOCK TABLES `category` WRITE;
/*!40000 ALTER TABLE `category` DISABLE KEYS */;
INSERT INTO `category` VALUES (1,'Main Category','https://example.com/image.jpg',NULL,1,'2025-07-22 15:21:43.000','2025-07-22 15:21:43.000'),(2,'SomeCategoryName','https://example.com/img.jpg',1,1,'2025-07-22 15:21:50.019','2025-07-22 15:21:50.019');
/*!40000 ALTER TABLE `category` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `databasescripts`
--

DROP TABLE IF EXISTS `databasescripts`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `databasescripts` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` longtext NOT NULL,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(50) NOT NULL,
  `Status` int NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `databasescripts`
--

LOCK TABLES `databasescripts` WRITE;
/*!40000 ALTER TABLE `databasescripts` DISABLE KEYS */;
INSERT INTO `databasescripts` VALUES (1,'DataEntity.Data.AutoExcutedScripts.20250426.01.add brand table.sql','2025-04-30 09:44:20.994','System',1),(2,'DataEntity.Data.AutoExcutedScripts.20250429.01.seed system setting table.sql','2025-05-02 11:16:26.867','System',1),(3,'DataEntity.Data.AutoExcutedScripts.20250505.01. add cetegory table.sql','2025-05-06 12:36:28.404','System',1),(4,'DataEntity.Data.AutoExcutedScripts.20250505.02. add product and productcategories tables.sql','2025-05-06 12:36:28.902','System',1),(5,'DataEntity.Data.AutoExcutedScripts.20250503.01.alter user profile table.sql','2025-05-07 11:39:04.679','System',1),(6,'DataEntity.Data.AutoExcutedScripts.20250507.01.Alter UserProfile Table.sql','2025-05-12 06:46:19.418','System',1),(7,'DataEntity.Data.AutoExcutedScripts.20250507.01. add promotion table.sql','2025-05-12 06:48:36.376','System',1),(8,'DataEntity.Data.AutoExcutedScripts.20250522.system setting table.sql','2025-06-25 11:25:19.898','System',1),(9,'DataEntity.Data.AutoExcutedScripts.20250513.01.add image column to product table.sql','2025-07-22 12:05:19.767','System',1);
/*!40000 ALTER TABLE `databasescripts` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detailslookup`
--

DROP TABLE IF EXISTS `detailslookup`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detailslookup` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `MasterId` int NOT NULL,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  `Code` varchar(300) DEFAULT NULL,
  `Value` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detailslookup`
--

LOCK TABLES `detailslookup` WRITE;
/*!40000 ALTER TABLE `detailslookup` DISABLE KEYS */;
/*!40000 ALTER TABLE `detailslookup` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detailslookuptranslation`
--

DROP TABLE IF EXISTS `detailslookuptranslation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detailslookuptranslation` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `DetailsLookupId` int NOT NULL,
  `Value` varchar(200) NOT NULL,
  `LanguageId` int NOT NULL,
  `IsDefault` tinyint(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detailslookuptranslation`
--

LOCK TABLES `detailslookuptranslation` WRITE;
/*!40000 ALTER TABLE `detailslookuptranslation` DISABLE KEYS */;
/*!40000 ALTER TABLE `detailslookuptranslation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `masterlookup`
--

DROP TABLE IF EXISTS `masterlookup`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `masterlookup` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  `Name` varchar(200) DEFAULT NULL,
  `Code` varchar(200) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `masterlookup`
--

LOCK TABLES `masterlookup` WRITE;
/*!40000 ALTER TABLE `masterlookup` DISABLE KEYS */;
/*!40000 ALTER TABLE `masterlookup` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `masterlookuptranslation`
--

DROP TABLE IF EXISTS `masterlookuptranslation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `masterlookuptranslation` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `MasterLookupId` int NOT NULL,
  `Name` varchar(200) NOT NULL,
  `LanguageId` int NOT NULL,
  `IsDefault` tinyint(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `masterlookuptranslation`
--

LOCK TABLES `masterlookuptranslation` WRITE;
/*!40000 ALTER TABLE `masterlookuptranslation` DISABLE KEYS */;
/*!40000 ALTER TABLE `masterlookuptranslation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `permission`
--

DROP TABLE IF EXISTS `permission`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `permission` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `PageUrl` longtext NOT NULL,
  `PageName` varchar(300) DEFAULT NULL,
  `PermissionKey` varchar(200) NOT NULL,
  `Description` longtext,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `permission`
--

LOCK TABLES `permission` WRITE;
/*!40000 ALTER TABLE `permission` DISABLE KEYS */;
/*!40000 ALTER TABLE `permission` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `product`
--

DROP TABLE IF EXISTS `product`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `product` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(255) NOT NULL,
  `BrandId` int NOT NULL,
  `OriginalPrice` decimal(10,2) NOT NULL,
  `SalePercentage` int NOT NULL,
  `Status` tinyint(1) NOT NULL,
  `CreatedBy` varchar(255) NOT NULL,
  `CreatedAt` datetime(3) NOT NULL,
  `Image` varchar(1000) DEFAULT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_BrandProduct` (`BrandId`),
  CONSTRAINT `FK_BrandProduct` FOREIGN KEY (`BrandId`) REFERENCES `brand` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `product`
--

LOCK TABLES `product` WRITE;
/*!40000 ALTER TABLE `product` DISABLE KEYS */;
INSERT INTO `product` VALUES (1,'exercitation dolor velit cupidatat',1,36164771.59,92645,0,'in deserunt','2025-07-22 19:51:13.076',NULL),(2,'exercitation dolor velit cupidatat',1,36164771.59,92645,0,'in deserunt','2025-07-22 19:51:17.344',NULL),(3,'exercitation dolor velit cupidatat',1,36164771.59,92645,0,'in deserunt','2025-07-22 19:51:20.496',NULL),(4,'Nike',1,36164771.59,92645,0,'in deserunt','2025-07-22 19:51:37.704',NULL),(5,'exercitation dolor velit cupidatat',1,500.00,15,0,'admin','2025-07-22 19:51:54.689',NULL);
/*!40000 ALTER TABLE `product` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `productcategory`
--

DROP TABLE IF EXISTS `productcategory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `productcategory` (
  `ProductId` int NOT NULL,
  `CategoryId` int NOT NULL,
  PRIMARY KEY (`ProductId`,`CategoryId`),
  KEY `FK_ProductCategory_Category` (`CategoryId`),
  CONSTRAINT `FK_ProductCategory_Category` FOREIGN KEY (`CategoryId`) REFERENCES `category` (`Id`),
  CONSTRAINT `FK_ProductCategory_Product` FOREIGN KEY (`ProductId`) REFERENCES `product` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `productcategory`
--

LOCK TABLES `productcategory` WRITE;
/*!40000 ALTER TABLE `productcategory` DISABLE KEYS */;
INSERT INTO `productcategory` VALUES (5,1),(5,2);
/*!40000 ALTER TABLE `productcategory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `promotions`
--

DROP TABLE IF EXISTS `promotions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `promotions` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Title` varchar(255) NOT NULL,
  `Subtitle` text,
  `Description` text,
  `CtaLink` varchar(255) NOT NULL,
  `ImageUrl` varchar(255) NOT NULL,
  `Status` int NOT NULL DEFAULT '1',
  `StartDate` datetime DEFAULT NULL,
  `EndDate` datetime DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `CreatedBy` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `promotions`
--

LOCK TABLES `promotions` WRITE;
/*!40000 ALTER TABLE `promotions` DISABLE KEYS */;
INSERT INTO `promotions` VALUES (1,'Today\'s Special','Best Aerial View in Town | 30% OFF','Limited quantities. See product detail pages for availability.','string','https://t90181059380.p.clickup-attachments.com/t90181059380/3feef7c1-b864-4de0-ae7d-0350ba01eeee/image.png',1,'2025-05-12 08:51:32','2025-05-12 08:51:32','0001-01-01 00:00:00','0001-01-01 00:00:00',NULL),(2,'mhmad awawdeh','test get api','Limited quantities. See product detail pages for availability.','string','https://t90181059380.p.clickup-attachments.com/t90181059380/3feef7c1-b864-4de0-ae7d-0350ba01eeee/image.png',1,'2025-05-12 08:51:32','2025-05-12 08:51:32','0001-01-01 00:00:00','0001-01-01 00:00:00',NULL),(3,'dolore ei','in esse consequat','amet in','dolore fugiat dolore','do occaecat deserunt nulla',-75649474,'1955-11-08 16:42:47','1964-01-23 11:10:11','0001-01-01 00:00:00','0001-01-01 00:00:00',NULL);
/*!40000 ALTER TABLE `promotions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `rolepermissions`
--

DROP TABLE IF EXISTS `rolepermissions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `rolepermissions` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `RoleId` varchar(450) NOT NULL,
  `PermissionId` int NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `rolepermissions`
--

LOCK TABLES `rolepermissions` WRITE;
/*!40000 ALTER TABLE `rolepermissions` DISABLE KEYS */;
/*!40000 ALTER TABLE `rolepermissions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `scriptstatus`
--

DROP TABLE IF EXISTS `scriptstatus`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `scriptstatus` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `IsExecuted` tinyint(1) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `scriptstatus`
--

LOCK TABLES `scriptstatus` WRITE;
/*!40000 ALTER TABLE `scriptstatus` DISABLE KEYS */;
INSERT INTO `scriptstatus` VALUES (1,1),(2,1);
/*!40000 ALTER TABLE `scriptstatus` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `systemlog`
--

DROP TABLE IF EXISTS `systemlog`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `systemlog` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(200) NOT NULL,
  `Component` varchar(200) NOT NULL,
  `StackTrace` longtext,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `systemlog`
--

LOCK TABLES `systemlog` WRITE;
/*!40000 ALTER TABLE `systemlog` DISABLE KEYS */;
/*!40000 ALTER TABLE `systemlog` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `systemsetting`
--

DROP TABLE IF EXISTS `systemsetting`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `systemsetting` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `CreatedOn` datetime(3) NOT NULL,
  `CreatedBy` varchar(256) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  `Name` longtext,
  `Value` longtext,
  `ShowInTheDashboard` tinyint(1) DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=18 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `systemsetting`
--

LOCK TABLES `systemsetting` WRITE;
/*!40000 ALTER TABLE `systemsetting` DISABLE KEYS */;
INSERT INTO `systemsetting` VALUES (1,'2025-04-30 09:44:20.252','System',1,NULL,'System Last Script','',NULL),(2,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_Source_Email','ghadeerfuture3@gmail.com',1),(3,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_SmtpClient','smtp.gmail.com',1),(4,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_ReplyTo','ghadeerfuture3@gmail.com',1),(5,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_Smtp_Port','587',1),(6,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_Error_Email','ghadeerfuture3@gmail.com',1),(7,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_Password','ucwq lkfb gzok jfly',1),(8,'2025-05-02 11:16:26.000','ayham',1,NULL,'System_Emails_Sender_Name','Ghadeer Future App',1),(9,'2025-06-25 11:25:19.000','System',1,NULL,'Header_Text','Welcome to the system',1),(10,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_Source_Email','ghadeerfuture3@gmail.com',1),(11,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_SmtpClient','smtp.gmail.com',1),(12,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_ReplyTo','ghadeerfuture3@gmail.com',1),(13,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_Smtp_Port','587',1),(14,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_Error_Email','ghadeerfuture3@gmail.com',1),(15,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_Password','ucwq lkfb gzok jfly',1),(16,'2025-07-22 12:17:00.000','ayham',1,NULL,'System_Emails_Sender_Name','Ghadeer Future App',1),(17,'2025-07-22 12:18:43.000','System',1,NULL,'Header_Text','Welcome to the system',1);
/*!40000 ALTER TABLE `systemsetting` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `systemsettingtranslation`
--

DROP TABLE IF EXISTS `systemsettingtranslation`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `systemsettingtranslation` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `SettingId` int NOT NULL,
  `LanguageId` int NOT NULL,
  `IsDefault` tinyint(1) NOT NULL,
  `Name` longtext NOT NULL,
  `Value` longtext NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `systemsettingtranslation`
--

LOCK TABLES `systemsettingtranslation` WRITE;
/*!40000 ALTER TABLE `systemsettingtranslation` DISABLE KEYS */;
/*!40000 ALTER TABLE `systemsettingtranslation` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `userprofile`
--

DROP TABLE IF EXISTS `userprofile`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `userprofile` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Username` varchar(256) NOT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `CreatedOn` datetime(3) NOT NULL,
  `Status` int NOT NULL,
  `DeletedOn` datetime(3) DEFAULT NULL,
  `LastLogin` datetime(3) DEFAULT NULL,
  `FirstName` varchar(255) NOT NULL,
  `LastName` varchar(255) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `userprofile`
--

LOCK TABLES `userprofile` WRITE;
/*!40000 ALTER TABLE `userprofile` DISABLE KEYS */;
INSERT INTO `userprofile` VALUES (1,'ayham.1398@gmail.com','ayham.1398@gmail.com','2025-05-07 11:44:16.319',1,NULL,NULL,'Ayham','Al-Duwairi'),(2,'mhmadawawdy5151@gmail.com','mhmadawawdy5151@gmail.com','2025-05-07 11:46:54.532',1,NULL,NULL,'mhmad','awawdeh'),(3,'awawdehmhmad2020@gmail.com','awawdehmhmad2020@gmail.com','2025-05-07 11:55:52.035',1,NULL,NULL,'mhmad','awawdeh'),(4,'mhmadawawdy51@gmail.com','mhmadawawdy51@gmail.com','2025-05-07 21:08:05.911',1,NULL,NULL,'mhmad','awawdeh'),(5,'malakmousa9512gmail.com','malakmousa9512gmail.com','2025-05-07 21:10:13.163',1,NULL,NULL,'Malak','Mousa'),(6,'wafa.horani@iih.digital','wafa.horani@iih.digital','2025-05-08 07:26:42.572',1,NULL,NULL,'wafaa','ahmad'),(7,'mohamaddardasawawdy2020@gmail.com','mohamaddardasawawdy2020@gmail.com','2025-05-08 12:19:05.166',1,NULL,NULL,'Mhmad','Awawdy'),(8,'mhmad@gmail.com','mhmad@gmail.com','2025-05-08 12:21:54.900',1,NULL,NULL,'Mhmad','Awawdy'),(9,'mahmoud@gmail.com','mahmoud@gmail.com','2025-05-08 12:26:04.437',1,NULL,NULL,'mahmoud','ahmad'),(10,'mhmadawawdy51@outlook.com','mhmadawawdy51@outlook.com','2025-05-08 12:34:15.693',1,NULL,NULL,'Mhmad','Awawdy'),(11,'yousefibrahim@gmail.com','yousefibrahim@gmail.com','2025-05-08 12:35:03.235',1,NULL,NULL,'yousef','ibrahim'),(12,'ahmad@gmail.com','ahmad@gmail.com','2025-05-08 13:14:54.304',1,NULL,NULL,'Mhmad','Awawdy'),(13,'malakahmad22@gmail.com','malakahmad22@gmail.com','2025-05-08 17:35:36.369',1,NULL,NULL,'malak','ahmad'),(14,'ahmad.thaher2003@gmail.com','ahmad.thaher2003@gmail.com','2025-05-12 09:01:07.133',1,NULL,NULL,'yousef','ahmad'),(15,'ameer1@gmail.com','ameer1@gmail.com','2025-05-12 09:11:45.150',1,NULL,NULL,'string','string'),(16,'mohamad.awawdeh@iih.digital','mohamad.awawdeh@iih.digital','2025-05-13 20:26:42.172',1,NULL,NULL,'Mhmad','Awawdy'),(17,'ameer1yaish1@hotmail.com','ameer1yaish1@hotmail.com','2025-05-14 08:32:53.349',1,NULL,NULL,'Ameer','Yaish'),(18,'nuha.thaher@iih.digital','nuha.thaher@iih.digital','2025-05-15 07:27:07.508',1,NULL,NULL,'Noha','Thaher'),(19,'cegevob314@inkight.com','cegevob314@inkight.com','2025-05-19 10:26:11.862',1,NULL,NULL,'Ayham','Al-Duwairi'),(20,'waseemsabra2@gmail.com','waseemsabra2@gmail.com','2025-05-19 20:21:43.920',1,NULL,NULL,'Waseem','Sabra'),(21,'test@example.com','test@example.com','2025-07-22 10:50:48.555',1,NULL,NULL,'amer','hatem');
/*!40000 ALTER TABLE `userprofile` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `wishlist`
--

DROP TABLE IF EXISTS `wishlist`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `wishlist` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` varchar(255) DEFAULT NULL,
  `SessionId` varchar(255) DEFAULT NULL,
  `ProductId` int NOT NULL,
  `CreatedAt` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `FK_Wishlist_User` (`UserId`),
  KEY `FK_Wishlist_Product` (`ProductId`),
  CONSTRAINT `FK_Wishlist_Product` FOREIGN KEY (`ProductId`) REFERENCES `product` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_Wishlist_User` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE SET NULL
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `wishlist`
--

LOCK TABLES `wishlist` WRITE;
/*!40000 ALTER TABLE `wishlist` DISABLE KEYS */;
INSERT INTO `wishlist` VALUES (3,'4145ce38-2860-44d3-8396-e109244a16f7','test-session-123',1,'2025-07-22 20:23:33'),(11,'4145ce38-2860-44d3-8396-e109244a16f7',NULL,1,'2025-07-22 19:33:20');
/*!40000 ALTER TABLE `wishlist` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-07-23  1:03:40
