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

create table user(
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