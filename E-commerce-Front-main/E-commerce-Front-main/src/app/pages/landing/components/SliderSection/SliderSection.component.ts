import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { Subscription, interval } from 'rxjs';

@Component({
  selector: 'app-slider-section',
  templateUrl: './SliderSection.component.html',
  styleUrls: ['./SliderSection.component.css'],
  imports: [CommonModule , RouterModule],
})
export class SliderSectionComponent implements OnInit, OnDestroy {
  slides = [
    {
      imageUrl: 'SliderSection/images/watch-slide.jpg',
      imageAltText: 'Smart Watch',
      label: 'Best Prices',
      titleText: 'Incredible Prices on All Your Favorite Items',
      subText: 'Get more for less on selected brands',
      buttonText: 'Shop Now'
    },
    {
      imageUrl: 'SliderSection/images/laptop-slide.jpg',
      imageAltText: 'Laptop',
      label: 'Hot Deals',
      titleText: 'Tech Deals That Won’t Last Long',
      subText: 'Up to 40% off selected tech items',
      buttonText: 'Browse Deals'
    },
    {
      imageUrl: 'SliderSection/images/speaker-slide.jpg',
      imageAltText: 'Bluetooth Speaker',
      label: 'Limited Time',
      titleText: 'Top Audio Gear For Less',
      subText: 'Experience premium sound quality today',
      buttonText: 'Explore Audio'
    }
  ];

  currentSlide = 0;
  autoSlideSub!: Subscription;

  ngOnInit(): void {
    this.autoSlideSub = interval(5000).subscribe(() => this.nextSlide());
  }

  nextSlide(): void {
    this.currentSlide = (this.currentSlide + 1) % this.slides.length;
  }

  ngOnDestroy(): void {
    this.autoSlideSub?.unsubscribe();
  }
}
