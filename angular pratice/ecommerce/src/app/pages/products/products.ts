import { Component } from '@angular/core';

interface ProductType {
  id: number;
  imageSrc: string;
  name: string;
  price: number;
  description: string;
}

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [],
  templateUrl: './products.html',
  styleUrl: './products.css'
})

export class Products {

  productDetails: ProductType[] = [
    {
      id: 1,
      imageSrc: 'https://via.placeholder.com/200',
      name: 'Laptop',
      price: 45000,
      description: 'High performance laptop'
    },
    {
      id: 2,
      imageSrc: 'https://via.placeholder.com/200',
      name: 'Mobile',
      price: 20000,
      description: 'Latest smartphone'
    }
  ];

}