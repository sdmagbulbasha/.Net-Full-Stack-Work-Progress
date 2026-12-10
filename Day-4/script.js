
// Student Information Management Application

// 1. JAVASCRIPT INTRODUCTION AND TOKENS

// This is a comment

console.log("Student Management Application");

// Identifiers: name, age, student
// Keywords: var, let, const
// Literals: "Magbul", 21, true
// Operators: +, -, *, =
// Separators: (), {}, [], ;, ,

let studentName = "Magbul";
let age = 21;
let course = "B.Tech IT";

console.log("Name:", studentName);
console.log("Age:", age);
console.log("Course:", course);


// 2. VARIABLES

// var example
var college = "SRGEC";
var college = "Gudlavalleru Engineering College"; // Redeclaration
college = "SRGEC"; // Reassignment

console.log("College:", college);

// let example
let marks = 85;
marks = 90; // Reassignment
console.log("Marks:", marks);

// const example
const rollNumber = 101;
// rollNumber = 102; // Error: Cannot reassign const

console.log("Roll Number:", rollNumber);

// Difference:
// var - redeclaration and reassignment allowed
// let - reassignment allowed, redeclaration not allowed
// const - reassignment and redeclaration not allowed


// 3. HOISTING

// var hoisting
console.log(a); // undefined
var a = 10;

// let hoisting
try {
    console.log(b);
} catch (error) {
    console.log("Let variable cannot be accessed before declaration");
}
let b = 20;

// const hoisting
try {
    console.log(c);
} catch (error) {
    console.log("Const variable cannot be accessed before declaration");
}
const c = 30;


// 4. DATA TYPES

let number = 100;
let string = "JavaScript";
let boolean = true;
let undefinedValue;
let nullValue = null;
let bigNumber = 12345678901234567890n;
let symbolValue = Symbol("student");
let student = {
    name: "Magbul",
    age: 21,
    course: "B.Tech IT"
};

console.log("Number:", number, typeof number);
console.log("String:", string, typeof string);
console.log("Boolean:", boolean, typeof boolean);
console.log("Undefined:", undefinedValue, typeof undefinedValue);
console.log("Null:", nullValue, typeof nullValue);
console.log("BigInt:", bigNumber, typeof bigNumber);
console.log("Symbol:", symbolValue, typeof symbolValue);
console.log("Object:", student, typeof student);

// Note: typeof null returns object because of
// a historical JavaScript behavior.


// Display student details on webpage

document.getElementById("details").innerHTML =
    "Name: " + studentName +
    "<br>Age: " + age +
    "<br>Course: " + course +
    "<br>College: " + college +
    "<br>Marks: " + marks;


// 5. ARRAYS

let students = [
    "Magbul",
    "Rahul",
    "Arjun",
    "Kiran",
    "Suresh",
    "Ravi",
    "Priya",
    "Anjali",
    "Vamsi",
    "Sai"
];

console.log("Original Array:", students);


// push() - Add element at end
students.push("Ramesh");
console.log("After push:", students);


// pop() - Remove last element
students.pop();
console.log("After pop:", students);


// shift() - Remove first element
students.shift();
console.log("After shift:", students);


// unshift() - Add element at beginning
students.unshift("Magbul");
console.log("After unshift:", students);

 
let selectedStudents = students.slice(0, 3);
console.log("Slice:", selectedStudents);


students.splice(2, 1, "Karthik");
console.log("After splice:", students);


console.log("Index of Priya:", students.indexOf("Priya"));


console.log("Is Rahul available:", students.includes("Rahul"));


console.log("Join:", students.join(", "));


let newStudents = ["Manoj", "Deepak"];
let allStudents = students.concat(newStudents);
console.log("Concat:", allStudents);


let reverseStudents = [...students].reverse();
console.log("Reverse:", reverseStudents);


let sortedStudents = [...students].sort();
console.log("Sort:", sortedStudents);


console.log("ForEach:");
students.forEach(function(name) {
    console.log(name);
});


// map() - Convert names to uppercase
let upperNames = students.map(function(name) {
    return name.toUpperCase();
});
console.log("Map:", upperNames);


let filteredNames = students.filter(function(name) {
    return name.length > 4;
});
console.log("Filter:", filteredNames);

let foundStudent = students.find(function(name) {
    return name.startsWith("S");
});
console.log("Find:", foundStudent);

document.getElementById("students").innerHTML =
    students.join("<br>");

document.getElementById("types").innerHTML =
    "Number: " + typeof number +
    "<br>String: " + typeof string +
    "<br>Boolean: " + typeof boolean +
    "<br>Undefined: " + typeof undefinedValue +
    "<br>Null: " + typeof nullValue +
    "<br>BigInt: " + typeof bigNumber +
    "<br>Symbol: " + typeof symbolValue +
    "<br>Object: " + typeof student;

console.log("Application Completed Successfully!");
