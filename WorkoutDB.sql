create database WorkoutDB
use WorkoutDB

create table Trainings(Id int identity primary key not null, Name nvarchar(100), Trainingdate Date not null, Duration int not null, Calories int not null)
insert into Trainings(Name, Trainingdate, Duration, Calories) values (N'Бег', '2026-11-28',30 ,250), (N'Силовая тренировка', '2026-11-29',45 ,320), 
(N'Велотренажёр', '2026-11-30',25 ,180), (N'Плавание', '2026-01-12',40 ,300), (N'Растяжка', '2026-02-12',20 ,100)

