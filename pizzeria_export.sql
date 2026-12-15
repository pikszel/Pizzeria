-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 15. 18:57
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `pizzeria`
--
CREATE DATABASE IF NOT EXISTS `pizzeria` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `pizzeria`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `categories`
--

CREATE TABLE `categories` (
  `Id` char(36) NOT NULL,
  `Name` varchar(40) NOT NULL,
  `Description` varchar(150) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `categories`
--

INSERT INTO `categories` (`Id`, `Name`, `Description`, `RegTime`) VALUES
('6afff9fd-23d6-542c-9b01-0b38f3f5e2d0', 'Különleges', 'Házi specialitások', '2026-06-25 07:17:31'),
('6ff7bcb2-fd60-525b-9dfa-dfc26ed23992', 'Húsos', 'Sonkás, szalámis, csirkés pizzák', '2026-05-02 07:09:42'),
('c58a3696-1061-50ff-80e3-e514c6dd8695', 'Vegetáriánus', 'Hús nélküli finomságok', '2026-10-16 19:47:23'),
('d03550cf-c079-5641-8bf4-78b58bb9ca0d', 'Klasszikus', 'Az olasz alapok', '2026-10-27 08:31:48');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `pizzas`
--

CREATE TABLE `pizzas` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Price` int(11) NOT NULL,
  `SizeCm` int(11) NOT NULL,
  `PrepMinutes` int(11) NOT NULL,
  `RegTime` datetime NOT NULL DEFAULT current_timestamp(),
  `CategoryId` char(36) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `pizzas`
--

INSERT INTO `pizzas` (`Id`, `Name`, `Price`, `SizeCm`, `PrepMinutes`, `RegTime`, `CategoryId`) VALUES
('276f2415-c8de-4704-90c1-49faa17525d5', 'Odyssey', 2001, 50, 20, '2026-12-15 17:49:08', 'c58a3696-1061-50ff-80e3-e514c6dd8695'),
('2a0273be-a30d-480e-b335-9bfacd08b75a', 'StarWars', 1977, 44, 21, '2026-12-15 17:27:33', '6afff9fd-23d6-542c-9b01-0b38f3f5e2d0'),
('42aa39af-397e-48e0-9348-76dfa1eb8ea4', 'BlackMirror', 2021, 33, 18, '2026-12-15 17:28:03', '6afff9fd-23d6-542c-9b01-0b38f3f5e2d0'),
('5afeeced-94b6-40d1-a25e-f6f236f66e73', 'BadBatch', 2024, 60, 60, '2026-12-15 18:55:23', '6ff7bcb2-fd60-525b-9dfa-dfc26ed23992'),
('6aeb3a6a-339f-443d-b9bb-cc2c24cf774d', 'BladeRunner', 1982, 32, 15, '2026-12-15 17:27:08', '6afff9fd-23d6-542c-9b01-0b38f3f5e2d0'),
('786bb83a-9543-4fbc-9227-d1f4e168346e', 'Dune', 1984, 30, 30, '2026-12-15 18:08:06', 'c58a3696-1061-50ff-80e3-e514c6dd8695');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`Id`);

--
-- A tábla indexei `pizzas`
--
ALTER TABLE `pizzas`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `CategoryId` (`CategoryId`);

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `pizzas`
--
ALTER TABLE `pizzas`
  ADD CONSTRAINT `pizzas_ibfk_1` FOREIGN KEY (`CategoryId`) REFERENCES `categories` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
