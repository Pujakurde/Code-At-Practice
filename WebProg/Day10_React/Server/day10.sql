create database DemoDB;

use DemoDB;

create table Emp(No int primary key auto_increment, Name varchar(50), Address varchar(50));
insert into Emp(Name, Address) values('Mahesh', 'Pune');
insert into Emp(Name, Address) values('Nilesh', 'Panji');
insert into Emp(Name, Address) values('Ramesh', 'Mumbai');
insert into Emp(Name, Address) values('Suresh', 'Chennai');

select * from Emp
