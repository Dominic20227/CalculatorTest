import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CalculatorService } from '../services/calculator.service';

@Component({
  selector: 'app-calculator',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './calculator.component.html',
  styleUrl: './calculator.component.scss'
})
export class CalculatorComponent {
  @Input() themeClass: string = '';
  @Output() close = new EventEmitter<void>();

  start: number | null = null;
  amount: number | null = null;
  result: number | string | null = null;

  constructor(private calculator: CalculatorService) {}

  isInteger(value: number | null): boolean {
    return value !== null && Number.isInteger(value);
  }

  isFormValid(): boolean {
    return this.isInteger(this.start) && this.isInteger(this.amount);
  }

  add(): void {
    if (!this.isFormValid()) return;
    this.calculator.add(this.start!, this.amount!).subscribe({
      next: value => this.result = value,
      error: () => this.result = 'Error'
    });
  }

  subtract(): void {
    if (!this.isFormValid()) return;
    this.calculator.subtract(this.start!, this.amount!).subscribe({
      next: value => this.result = value,
      error: () => this.result = 'Error'
    });
  }

  onClose(): void {
    this.close.emit();
  }
}
