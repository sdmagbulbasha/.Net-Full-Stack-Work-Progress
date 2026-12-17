import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-about',
  imports: [RouterLink],
  templateUrl: './about.html',
  styleUrl: './about.css'
})

export class About {

  branches = [
    {
      code: 'CSE',
      name: 'Computer Science and Engineering',
      icon: '💻',
      description: 'Software development, programming and computer technologies.'
    },
    {
      code: 'ECE',
      name: 'Electronics and Communication Engineering',
      icon: '🔌',
      description: 'Electronics, communication systems and embedded technologies.'
    },
    {
      code: 'IT',
      name: 'Information Technology',
      icon: '🌐',
      description: 'Web development, databases, networking and information systems.'
    }
  ];

}
