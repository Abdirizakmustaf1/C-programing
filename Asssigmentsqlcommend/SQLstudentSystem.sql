
CREATE DATABASE SchoolDB;



USE SchoolDB;



CREATE TABLE Student (
    StudentID INT PRIMARY KEY NOT NULL,
    StudentName VARCHAR(50) NOT NULL,
    Age INT NOT NULL,
    Gender VARCHAR(10) NOT NULL,
    Phone VARCHAR(20) UNIQUE NOT NULL
);


INSERT INTO Student
(StudentID, StudentName, Age, Gender, Phone)
VALUES
(1, 'Ahmed', 20, 'Male', '0612345678'),
(2, 'Ali', 22, 'Male', '0612345679'),
(3, 'Amina', 19, 'Female', '0612345680'),
(4, 'Hassan', 21, 'Male', '0612345681'),
(5, 'Fatima', 18, 'Female', '0612345682');



SELECT * FROM Student;


DROP TABLE Student