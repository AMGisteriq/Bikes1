-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 03, 2025 at 11:12 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `bike`
--

-- --------------------------------------------------------

--
-- Table structure for table `bikes`
--

CREATE TABLE `bikes` (
  `Id` int(11) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Brand` varchar(255) NOT NULL,
  `Description` varchar(255) NOT NULL,
  `Price` decimal(10,0) NOT NULL,
  `ImageUrl` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bikes`
--

INSERT INTO `bikes` (`Id`, `Name`, `Brand`, `Description`, `Price`, `ImageUrl`) VALUES
(1, 'Cube Attention', 'Cube', 'Много здрав планински велосипед\r\n\r\nCube Attention е много универсален велосипед — подходящ за:\r\n\r\nКрос-кънтри, горски/гравийни/черни пътища, лесни до средно трудни пътеки. Предната вилка с окачване + по-широки гуми помагат да се кара удобно по неравности.', 1899, '/images/7F764F63C05A47BD861E6BAB8F8797B5.jpg cube.jpg'),
(2, 'Scott Gambler', 'Scott', 'Scott Gambler е специализиран downhill / freeride / даунхил / техничен MTB — не “крос-кънтри” или лек “all-round” байк. \r\n', 2499, '/images/scott.jpg'),
(3, 'Specialized Rockhopper', 'Specialized', 'Идеален за приключения извън пътя\r\n\r\nУниверсално каране — град, асфалт, черни пътища, ежедневна употреба. \r\nРамката е лека и здрава (алуминиева), велосипедът е достатъчно стабилен, за да бъде удобен и по асфалт, и по неравни настилки.\r\n', 2199, '/images/specialized.jpg'),
(4, 'Trek Marlin', 'Trek', 'Вземаш комфорт и сигурност — няма да ти е “независимо” дали е асфалт, черен път, горска пътека — Marlin ще се справи.\r\n\r\nИмаш универсалност — не трябва да имаш 2–3 различни велосипеда; този ще върши работа за много неща.\r\n\r\nДобро съотношение качество / це', 2799, '/images/trekmarlin.jpg');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `bikes`
--
ALTER TABLE `bikes`
  ADD PRIMARY KEY (`Id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `bikes`
--
ALTER TABLE `bikes`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
