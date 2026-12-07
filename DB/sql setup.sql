


SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0;
SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0;
SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';


CREATE DATABASE IF NOT EXISTS `ttrp_storage` CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci;
USE `ttrp_storage`;



-- -----------------------------------------------------
-- Table `ttrp_storage`.`record`
-- -----------------------------------------------------
CREATE TABLE IF NOT EXISTS `ttrp_storage`.`record` (
  `id` INT UNSIGNED NOT NULL AUTO_INCREMENT,
  `url` VARCHAR(200) NOT NULL,
  `date_added` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE INDEX `url_UNIQUE` (`url` ASC) VISIBLE)
ENGINE = InnoDB;

-- MySQL
-- INSERT IGNORE INTO `ttrp_storage`.`record` (url)
-- VALUES 
-- 	("1"), 
--     ("2");
    
-- SQLite
-- INSERT OR IGNORE INTO `ttrp_storage`.`record` (url)
-- VALUES 
-- 	("1"), 
--     ("2");


SET SQL_MODE=@OLD_SQL_MODE;
SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS;
SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS;



