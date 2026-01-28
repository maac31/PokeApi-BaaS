-- ==========================================
-- ExploradorBaasPokeApi - Script MySQL
-- Base: explorador_baas_poke
-- ==========================================

CREATE DATABASE IF NOT EXISTS `explorador_baas_poke`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE `explorador_baas_poke`;

CREATE TABLE IF NOT EXISTS `pokemons` (
  `Id` INT NOT NULL,
  `Nombre` VARCHAR(120) NOT NULL,
  `FechaActualizacionUtc` DATETIME(6) NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
