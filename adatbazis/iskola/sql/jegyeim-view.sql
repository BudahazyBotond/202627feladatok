-- 10. feladat
DROP VIEW IF EXISTS `jegyeim`;
CREATE VIEW `jegyeim` AS 
    SELECT `tantargyak`.`nev`, `jegyek`.`jegy`, `jegyek`.`tanar`, `jegyek`.`beirva`
    FROM `jegyek`
    INNER JOIN `tantargyak`
        ON `tantargyak`.`id` = `jegyek`.`tantargy_id`
    WHERE `jegyek`.`diak` = SUBSTRING_INDEX(USER(),"@",1); 
-- SUBSTRING_INDEX -> elvágja az 1. param stringet 2. param alapján a 3. param előfordulásnál

-- 