CREATE ROLE `tanar`;
GRANT SELECT, INSERT, UPDATE, DELETE ON `iskola`.`jegyek` TO `tanar`;
CREATE USER `Jocika`@'%' IDENTIFIED BY 'Jocika';
GRANT `tanar` TO `Jocika`@'%';
SET DEFAULT ROLE `tanar` TO `Jocika`@'%';