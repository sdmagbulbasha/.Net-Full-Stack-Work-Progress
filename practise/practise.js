"use strict";
//
class father {
    house() {
        console.log("I am father");
    }
}
class son extends father {
    father() {
        console.log("i am son");
    }
}
let obj = new son();
obj.house();
obj.father();
//
class animal {
    sounds() {
        console.log("I am animal");
    }
}
class dog extends animal {
    bark() {
        console.log("I am dog");
    }
}
class cat extends animal {
    skip() {
        console.log("iam cat");
    }
}
let obj1 = new dog();
obj1.sounds();
obj1.bark();
