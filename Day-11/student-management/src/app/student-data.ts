// Student Interface

export interface Student {
    id: number;
    name: string;
    department: string;
    image: string;
    email: string;
    year: string;
}

// Static Student Data

export const students: Student[] = [

    {
        id: 101,
        name: "Sai Koti",
        department: "IT",
        image: "https://i.pravatar.cc/150?img=12",
        email: "sai@example.com",
        year: "4th Year"
    },

    {
        id: 102,
        name: "Ram Kumar",
        department: "CSE",
        image: "https://i.pravatar.cc/150?img=11",
        email: "ram@example.com",
        year: "3rd Year"
    },

    {
        id: 103,
        name: "Ravi Teja",
        department: "ECE",
        image: "https://i.pravatar.cc/150?img=13",
        email: "ravi@example.com",
        year: "2nd Year"
    },

    {
        id: 104,
        name: "Kiran Kumar",
        department: "IT",
        image: "https://i.pravatar.cc/150?img=14",
        email: "kiran@example.com",
        year: "4th Year"
    },

    {
        id: 105,
        name: "Arjun Reddy",
        department: "CSE",
        image: "https://i.pravatar.cc/150?img=15",
        email: "arjun@example.com",
        year: "3rd Year"
    },

    {
        id: 106,
        name: "Vijay Kumar",
        department: "ECE",
        image: "https://i.pravatar.cc/150?img=33",
        email: "vijay@example.com",
        year: "2nd Year"
    }

];
