CREATE DATABASE student_results_system;

USE student_results_system;

CREATE TABLE users(
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOt NULL,
    full_name VARCHAR(100) NOT NULL,
    role ENUM('Admin', 'Student') NOT NULL
    );
    
CREATE TABLE students(
   student_id INT AUTO_INCREMENT PRIMARY KEY,
   reg_no VARCHAR(30) UNIQUE NOT NULL,
   full_name VARCHAR(100) NOT NULL,
   department VARCHAR(100),
   course VARCHAR(100),
   year_of_study int
   );
   
CREATE TABLE units(
    unit_id INT AUTO_INCREMENT PRIMARY KEY,
    unit_code VARCHAR(20) NOT NULL,
    unit_name VARCHAR(100) NOT NULL,
    credit_hours int
    );
    
CREATE TABLE results(
    result_id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT,
    unit_id INT,
    marks DECIMAL(5, 2),
    grade VARCHAR(2),
    
    FOREIGN KEY(student_id) REFERENCES students(student_id),
    FOREIGN KEY(unit_id) REFERENCES units(unit_id)
    );
    
    