drop database if exists catalog;
create database catalog;
use catalog;

create table film(
id int primary key,
title varchar(45),
year int,
director varchar(45),
description varchar(45),
rating int
);

create table genre(
id int primary key,
name varchar(45),
description varchar(45)
);

create table actor(
id int primary key,
name varchar(45),
age int,
nationality varchar(45)
);

create table userr(
id int primary key,
username varchar(45),
password varchar(45),
role varchar(45)
);

create table filmActor(
id int primary key,
filmID int,
ActorID int,
foreign key(FilmID) references film(id),
foreign key(ActorID) references actor(id)
);

create table FilmGenre(
id int primary key,
FilmID int,
GenreID int,
foreign key(FilmID) references film(id),
foreign key(GenreID) references genre(id)
);


INSERT INTO film VALUES
(1,'Inception',2010,'Christopher Nolan','Dreams and mind',9),
(2,'Interstellar',2014,'Christopher Nolan','Space travel',10),
(3,'The Matrix',1999,'Wachowski','Virtual world',9),
(4,'Gladiator',2000,'Ridley Scott','Roman empire',8),
(5,'Avatar',2009,'James Cameron','Alien planet',8),
(6,'Titanic',1997,'James Cameron','Ship disaster',9),
(7,'The Dark Knight',2008,'Christopher Nolan','Batman vs Joker',10),
(8,'Fight Club',1999,'David Fincher','Underground fight',9),
(9,'Forrest Gump',1994,'Robert Zemeckis','Life story',10),
(10,'The Godfather',1972,'Francis Ford Coppola','Mafia family',10),
(11,'The Shawshank Redemption',1994,'Frank Darabont','Prison escape',10),
(12,'Pulp Fiction',1994,'Quentin Tarantino','Crime stories',9),
(13,'The Lord of the Rings',2001,'Peter Jackson','Fantasy epic',10),
(14,'The Hobbit',2012,'Peter Jackson','Middle-earth',8),
(15,'Joker',2019,'Todd Phillips','Villain origin',9),
(16,'Dune',2021,'Denis Villeneuve','Desert planet',8),
(17,'Blade Runner 2049',2017,'Denis Villeneuve','Future world',8),
(18,'Mad Max Fury Road',2015,'George Miller','Post-apocalypse',9),
(19,'Parasite',2019,'Bong Joon-ho','Social thriller',9),
(20,'Whiplash',2014,'Damien Chazelle','Music pressure',9);

INSERT INTO genre VALUES
(1,'Sci-Fi','Science fiction'),
(2,'Action','Action movies'),
(3,'Drama','Dramatic films'),
(4,'Adventure','Adventurous films'),
(5,'Thriller','Thrilling movies'),
(6,'Fantasy','Fantasy worlds'),
(7,'Crime','Criminal stories'),
(8,'Comedy','Comedy films'),
(9,'Romance','Love stories'),
(10,'Mystery','Mystery films'),
(11,'Horror','Horror movies'),
(12,'Biography','Life stories'),
(13,'War','War films'),
(14,'Music','Musical films'),
(15,'Animation','Animated films'),
(16,'Family','Family movies'),
(17,'Western','Western films'),
(18,'History','Historical films'),
(19,'Sport','Sport movies'),
(20,'Documentary','Documentary films');

INSERT INTO actor VALUES
(1,'Leonardo DiCaprio',49,'USA'),
(2,'Matthew McConaughey',55,'USA'),
(3,'Keanu Reeves',60,'Canada'),
(4,'Russell Crowe',61,'New Zealand'),
(5,'Brad Pitt',61,'USA'),
(6,'Johnny Depp',61,'USA'),
(7,'Tom Hanks',68,'USA'),
(8,'Christian Bale',51,'UK'),
(9,'Robert De Niro',81,'USA'),
(10,'Al Pacino',84,'USA'),
(11,'Morgan Freeman',87,'USA'),
(12,'Samuel L. Jackson',76,'USA'),
(13,'Elijah Wood',44,'USA'),
(14,'Joaquin Phoenix',50,'USA'),
(15,'Ryan Gosling',44,'Canada'),
(16,'Charlize Theron',49,'South Africa'),
(17,'Song Kang-ho',57,'South Korea'),
(18,'Miles Teller',38,'USA'),
(19,'Harrison Ford',82,'USA'),
(20,'Zendaya',28,'USA');

INSERT INTO userr VALUES
(1,'admin','admin123','ADMIN'),
(2,'rado','pass1','USER'),
(3,'ivan','pass2','USER'),
(4,'maria','pass3','USER'),
(5,'georgi','pass4','USER'),
(6,'petar','pass5','USER'),
(7,'elena','pass6','USER'),
(8,'nikolay','pass7','USER'),
(9,'stefan','pass8','USER'),
(10,'alex','pass9','USER'),
(11,'user11','pass11','USER'),
(12,'user12','pass12','USER'),
(13,'user13','pass13','USER'),
(14,'user14','pass14','USER'),
(15,'user15','pass15','USER'),
(16,'user16','pass16','USER'),
(17,'user17','pass17','USER'),
(18,'user18','pass18','USER'),
(19,'user19','pass19','USER'),
(20,'moderator','mod123','MOD');


INSERT INTO filmActor VALUES
(1,1,1),
(2,2,2),
(3,3,3),
(4,4,4),
(5,8,5),
(6,6,6),
(7,9,7),
(8,7,8),
(9,10,9),
(10,10,10),
(11,11,11),
(12,12,12),
(13,13,13),
(14,15,14),
(15,17,15),
(16,18,16),
(17,19,17),
(18,20,18),
(19,17,19),
(20,16,20);


INSERT INTO FilmGenre VALUES
(1,1,1),
(2,1,2),
(3,2,1),
(4,3,1),
(5,3,2),
(6,4,2),
(7,4,3),
(8,5,4),
(9,6,9),
(10,7,2),
(11,7,5),
(12,8,3),
(13,9,3),
(14,10,7),
(15,11,3),
(16,12,7),
(17,13,6),
(18,14,6),
(19,18,2),
(20,20,14);
