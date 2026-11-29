-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: db_rastro
-- ------------------------------------------------------
-- Server version	8.0.46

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
-- Table structure for table `categorias`
--
-- ESTA SECCION ES PARA CREAR BASE DE DATOS Y EL USUARIO CONTROLADOR
create database db_rastro;
-- Crear usuario
CREATE USER 'app_rastro'@'localhost'
IDENTIFIED BY 'APP_r@stro';

-- Asignar permisos sobre db_Rastro
GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE
ON db_Rastro.*
TO 'app_rastro'@'localhost';

-- Aplicar permisos
FLUSH PRIVILEGES;

--- FIN DE CREACION DE BASE DE DATOS Y USUARIO 
DROP TABLE IF EXISTS `categorias`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `categorias` (
  `id_categoria` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `descripcion` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `estado` tinyint(1) NOT NULL DEFAULT '1',
  `fecha_creacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_categoria`),
  UNIQUE KEY `uq_categorias_nombre` (`nombre`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `categorias`
--

LOCK TABLES `categorias` WRITE;
/*!40000 ALTER TABLE `categorias` DISABLE KEYS */;
INSERT INTO `categorias` VALUES (1,'Motores','Los diferentes tipos de motores de los vehiculos que se manejan',1,'2026-11-26 21:49:04'),(2,'Puertas','Incluye todas las puertas y portones que cuenten los vehiculos, excluye tapa de motor o tapa de baul',1,'2026-11-26 21:49:35'),(3,'Guardafangos','Guardafangos de los vehiculos',1,'2026-11-27 18:57:54'),(4,'Parabrisas','Parabrisas de vehiculos',1,'2026-11-28 14:24:55');
/*!40000 ALTER TABLE `categorias` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `clientes`
--

DROP TABLE IF EXISTS `clientes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clientes` (
  `id_cliente` int NOT NULL AUTO_INCREMENT,
  `nombre_completo` varchar(100) NOT NULL,
  `cedula` varchar(30) NOT NULL,
  `telefono` varchar(20) NOT NULL,
  `correo` varchar(150) DEFAULT NULL,
  `direccion` varchar(255) DEFAULT NULL,
  `estado` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_cliente`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clientes`
--

LOCK TABLES `clientes` WRITE;
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` VALUES (1,'Emanuel Vargas','8-1203-14423','802324','elmio@gmail.com','Mi casa',1),(2,'Aimee Matias','4-2323-23232','8823231','aimee@utp.ac.pa','Nose donde vive ella dice que ciudad radial',1),(3,'Cliente desactivar','123124','232131','q@gmail','NOSE',0),(4,'Ellis Anria','8-23224','231313','noseellis@ellis.com','Preguntale a ellis si lo ves',1),(5,'Juan Perez','E-23242-223','6603223','juan@gmail.com','Tocumen AutoRepairs',1);
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalle_ventas`
--

DROP TABLE IF EXISTS `detalle_ventas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalle_ventas` (
  `id_detalle` int NOT NULL AUTO_INCREMENT,
  `id_venta` int NOT NULL,
  `id_inventario` int NOT NULL,
  `cantidad` int unsigned NOT NULL,
  `precio_unitario` decimal(10,2) NOT NULL,
  `subtotal_linea` decimal(12,2) NOT NULL,
  PRIMARY KEY (`id_detalle`),
  KEY `idx_detalle_venta` (`id_venta`),
  KEY `idx_detalle_inventario` (`id_inventario`),
  CONSTRAINT `fk_detalle_inventario` FOREIGN KEY (`id_inventario`) REFERENCES `inventario` (`id_inventario`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_detalle_venta` FOREIGN KEY (`id_venta`) REFERENCES `ventas` (`id_venta`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalle_ventas`
--

LOCK TABLES `detalle_ventas` WRITE;
/*!40000 ALTER TABLE `detalle_ventas` DISABLE KEYS */;
INSERT INTO `detalle_ventas` VALUES (1,1,2,3,200.00,600.00),(2,2,2,3,200.00,600.00),(3,2,1,1,280.00,280.00),(4,3,3,2,500.00,1000.00),(5,3,4,1,750.00,750.00);
/*!40000 ALTER TABLE `detalle_ventas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventario`
--

DROP TABLE IF EXISTS `inventario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventario` (
  `id_inventario` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `descripcion` text COLLATE utf8mb4_unicode_ci,
  `id_categoria` int NOT NULL,
  `marca_vehiculo` varchar(80) COLLATE utf8mb4_unicode_ci NOT NULL,
  `modelo_vehiculo` varchar(80) COLLATE utf8mb4_unicode_ci NOT NULL,
  `anio_vehiculo` smallint unsigned NOT NULL,
  `precio` decimal(10,2) NOT NULL,
  `cantidad` int unsigned NOT NULL DEFAULT '0',
  `estado` tinyint(1) NOT NULL DEFAULT '1',
  `usuario_creador` int NOT NULL,
  `usuario_modificador` int DEFAULT NULL,
  `fecha_creacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `fecha_modificacion` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  `firma_digital` varchar(512) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`id_inventario`),
  KEY `fk_inventario_creador` (`usuario_creador`),
  KEY `fk_inventario_modificador` (`usuario_modificador`),
  KEY `idx_inventario_nombre` (`nombre`),
  KEY `idx_inventario_categoria` (`id_categoria`),
  KEY `idx_inventario_vehiculo` (`marca_vehiculo`,`modelo_vehiculo`,`anio_vehiculo`),
  KEY `idx_inventario_estado` (`estado`),
  CONSTRAINT `fk_inventario_categoria` FOREIGN KEY (`id_categoria`) REFERENCES `categorias` (`id_categoria`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_inventario_creador` FOREIGN KEY (`usuario_creador`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_inventario_modificador` FOREIGN KEY (`usuario_modificador`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `chk_inventario_precio` CHECK ((`precio` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventario`
--

LOCK TABLES `inventario` WRITE;
/*!40000 ALTER TABLE `inventario` DISABLE KEYS */;
INSERT INTO `inventario` VALUES (1,'Guardafango izquierdo','Guardafango delantero izquierdo',3,'Toyota','Corolla',2020,280.00,199,1,1,4,'2026-11-27 19:02:16','2026-11-28 18:21:43','MvJ7TfzsP3YBv/iXYWwZtO8eK+3IEBq4ucFzde1Dy/ARXjBE+mDDS5VplvrHnOPr5T01RbLZVZ66hdT/byjoHuuY4bfCMy5++j6BuFNFSg4THpsVpdmMU72zq6wILRPTTFK3JDL/5FdXLJ6wj1c6WmSZ1eDv+nJ+sO7RTSb2ziHYFR9/faK0425wgM4TFwfkDsdUN+wEd2/F5H21b4pm9/oXoaIxnxR6OsIVT/u7ulnBzaP3qJ24S3lcbR3gwwEGnDgmtbUMy+2nooX+eC0VlIyz0Cjw6lcrZ7BWiDPqob+gueIGuAUSYYVZAnWp8I5862teHF3tIxF/5GVo7h91Xw=='),(2,'Puerta delantera Izquierda','Puerta delantera izquierda',2,'Toyota','Corolla',2020,200.00,24,1,1,4,'2026-11-27 19:05:41','2026-11-28 18:21:43','o7wGvaDsF6NDZhS4DsiysEtzW5NjCarfOk/W/Dn5SLcBtrfR6wt1+DVIkC/EtriDizaYzGwNC7gPPSieLuqZ1vWSoy1SP5zIwi+FyshGv5NqaUoKzjVvKqf8AXaeV66cWVvAYBTfu2pW8ozRTuzKvBm/Qw9CDaw8Muta26Bpg8PU5jokv1rS56SnsYxjYSPryhu3WT6HDfBuxL6XKhbsBmS4siQ+KIgwyJzvc4WkEj5yOSuK7xXKxAA6BRYXnM8b5bLi1UI+77w/+bhxIO94FZzYGzFd1pH8fOVkpMWJ5g4+zxg03TLcJubLG9Jh3IdtqnSO0Vmjdnsqaqcu/s2SCw=='),(3,'Parabrisas delantero','Parabrisas',4,'BMW','X5',2023,500.00,1,1,4,4,'2026-11-28 14:21:28','2026-11-28 19:10:07','sXPqfGJrAjPij6I60gZqLTEeNSFAnbf1QREHArEZ9nRjqIb0ze8Rkgw5oEBcVhI7/x2xu1e4uFupQONkzJq123XmF/tsEfjh99P2J1us5hRzogkRXLdmZIZeFEiy4j8Xv0Rlq/b/AdJv6uHxDy4kDc3AMcr/r60VcNnRGZnuXVLgh5aMzrD1ptISWsMm2KHtk43EYRB0JzQEoKuuLeYWNjhstbhmOdLfchGkJ/ZZxdYKKi6nUjXQbQChUlvaWeLyFnJ4q5QkkL+PZyYYj393/h/40KICiFvcCBV9DGFjdSJPN22zNBU/ysvHJfI3ftmUGMCi8evRZ9ztRr+317InHw=='),(4,'Puerta de baul','Puertas de Baul,o tapa de maletero de infinity',2,'Infinity','QX80',2017,750.00,2,1,4,4,'2026-11-28 14:21:32','2026-11-28 19:10:07','zlNPlEXAxOMz1RkcKgAm9wyuVkei5PKm+bxPAgPWFStvuCp1nroimT/tz4BvehbK3fTtmfkke7ryAxDeunH/KuGhdPDOP0M+CU07iaKXSOPx8q3tTyvLw4RRkes47wJzmqXSLFvc/bEzYaLPBFLUfMdXbn4n/cx8XzX/7jp+Z01esko0xQ7scVJzPgkjTsUETbfmJZmUN6llIJ+ARsaC6mHuBtrZE3F6ycoCntiwdtc4q/PY/ETlNI5FxfGVWm57ku3PALFz5HKgnebkFxu/ibsjBZnOBtacjnnxRjAY5ci3u/XuRFDaUh2kXE2zUO6vJdg3qobX77hM0993RDopDA==');
/*!40000 ALTER TABLE `inventario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventario_fotos`
--

DROP TABLE IF EXISTS `inventario_fotos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventario_fotos` (
  `id_foto` int NOT NULL AUTO_INCREMENT,
  `id_inventario` int NOT NULL,
  `ruta_archivo` varchar(500) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nombre_archivo` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `es_principal` tinyint(1) NOT NULL DEFAULT '0',
  `fecha_creacion` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id_foto`),
  KEY `idx_fotos_inventario` (`id_inventario`),
  KEY `idx_fotos_principal` (`id_inventario`,`es_principal`),
  CONSTRAINT `fk_fotos_inventario` FOREIGN KEY (`id_inventario`) REFERENCES `inventario` (`id_inventario`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventario_fotos`
--

LOCK TABLES `inventario_fotos` WRITE;
/*!40000 ALTER TABLE `inventario_fotos` DISABLE KEYS */;
INSERT INTO `inventario_fotos` VALUES (1,1,'~/Imagenes/Inventario/97bd5a44d39244c29f30ce3df2b8722f.jpg','97bd5a44d39244c29f30ce3df2b8722f.jpg',1,'2026-11-27 19:02:16'),(2,2,'~/Imagenes/Inventario/7f974c637b734a5ea85b5c34bce2a7ce.jpg','7f974c637b734a5ea85b5c34bce2a7ce.jpg',1,'2026-11-27 19:05:41'),(5,4,'~/Imagenes/Inventario/27fcdb35aacd47ac9ca5f16d8ae227cf.jpg','27fcdb35aacd47ac9ca5f16d8ae227cf.jpg',1,'2026-11-28 14:21:32'),(6,4,'~/Imagenes/Inventario/cb2352856d664afa8fb24dc0013960f9.jpg','cb2352856d664afa8fb24dc0013960f9.jpg',0,'2026-11-28 14:21:32'),(7,3,'~/Imagenes/Inventario/0c69732cd1f34cbba0db4dc3659ea138.jpg','0c69732cd1f34cbba0db4dc3659ea138.jpg',1,'2026-11-28 14:24:33');
/*!40000 ALTER TABLE `inventario_fotos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuarios` (
  `id_usuario` int NOT NULL AUTO_INCREMENT,
  `nombre_usuario` varchar(50) NOT NULL,
  `passhash` varchar(255) NOT NULL,
  `nombre_completo` varchar(100) NOT NULL,
  `rol` varchar(30) NOT NULL,
  `estado` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`id_usuario`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'admin','OmBYCn8Hc7hpDx5SVAWDWg==:mYjUObm6wAXexgnAaDtrSudPVAJIf1TwWCz2vShoDH8=','Administrador del Sistema','Administrador',1),(2,'operador01','Gu4uRAGTt1bkMK0GSr41vQ==:NgcZdZ7hoeGpx3SRscM/FQKMvfd75faxupYi+RLxgCI=','Operador de Prueba','Operador',1),(3,'Aimee.matias','pmdjim4QeFonTuBguM5XDw==:BB06ys3DFeS/K2K134iElHBdO/QKtwJ7S2pDgQ0PGQM=','Aimee Matias','Operador',1),(4,'emanuel','Np96buRVMC5pd0GmL4FWXQ==:bzkzYZ+PnXWkdNDIEYSz7QF3pXJu3EfeZp9571pgo7A=','Emanuel Vargas','Administrador',1),(5,'ellis.anria','vtRCkC1H9DyGhaad7ORnIA==:78cdi8CcTQEn6HROzqnfD25ggq9eSPSXClIfDPnFyQA=','Ellis Anria','Vendedor',1);
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ventas`
--

DROP TABLE IF EXISTS `ventas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ventas` (
  `id_venta` int NOT NULL AUTO_INCREMENT,
  `id_cliente` int NOT NULL,
  `id_usuario` int NOT NULL,
  `fecha_venta` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `subtotal` decimal(12,2) NOT NULL,
  `porcentaje_itbms` decimal(5,2) NOT NULL DEFAULT '7.00',
  `itbms` decimal(12,2) NOT NULL,
  `total` decimal(12,2) NOT NULL,
  `estado` enum('Completada','Anulada') COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Completada',
  PRIMARY KEY (`id_venta`),
  KEY `idx_ventas_cliente` (`id_cliente`),
  KEY `idx_ventas_usuario` (`id_usuario`),
  KEY `idx_ventas_fecha` (`fecha_venta`),
  KEY `idx_ventas_estado` (`estado`),
  CONSTRAINT `fk_ventas_cliente` FOREIGN KEY (`id_cliente`) REFERENCES `clientes` (`id_cliente`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_ventas_usuario` FOREIGN KEY (`id_usuario`) REFERENCES `usuarios` (`id_usuario`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ventas`
--

LOCK TABLES `ventas` WRITE;
/*!40000 ALTER TABLE `ventas` DISABLE KEYS */;
INSERT INTO `ventas` VALUES (1,2,4,'2026-11-27 22:38:05',600.00,7.00,42.00,642.00,'Completada'),(2,4,4,'2026-11-28 09:06:42',880.00,7.00,61.60,941.60,'Completada'),(3,5,4,'2026-11-28 19:10:07',1750.00,7.00,122.50,1872.50,'Completada');
/*!40000 ALTER TABLE `ventas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'db_rastro'
--

--
-- Dumping routines for database 'db_rastro'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-11-28 19:51:19
