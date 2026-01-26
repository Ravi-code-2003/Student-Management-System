CREATE TABLE Students (
    Id INT IDENTITY(1,1) PRIMARY KEY,     
    FullName NVARCHAR(150) NOT NULL,         
    Address NVARCHAR(250),                   
    DateOfBirth DATE,                       
    Gender NVARCHAR(10),                    
    Email NVARCHAR(100),                     
    Telephone NVARCHAR(20) NOT NULL UNIQUE  
);

SELECT * FROM Students;

