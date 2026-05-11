import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'highlightNumbers',
  standalone: true
})
export class HighlightNumbersPipe implements PipeTransform {
  transform(value: string): string {
    if (!value) return value;
    return value.replace(/\d+(\.\d+)?/g, match =>
      `<span class="highlight-number">${match}</span>`
    );
  }
}
