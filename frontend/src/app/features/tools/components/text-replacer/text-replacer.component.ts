import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Component({
  selector: 'app-text-replacer',
  standalone: false,
  templateUrl: './text-replacer.component.html',
  styleUrls: ['./text-replacer.component.scss'],
})
export class TextReplacerComponent {
  form: FormGroup;
  outputText = '';
  replaceCount = 0;

  constructor(private fb: FormBuilder) {
    this.form = this.fb.group({
      inputText: ['', Validators.required],
      findText: ['', Validators.required],
      replaceWith: [''],
      caseSensitive: [false],
      replaceAll: [true],
    });
  }

  replace(): void {
    const { inputText, findText, replaceWith, caseSensitive, replaceAll } = this.form.value;
    if (!inputText || !findText) return;

    const flags = caseSensitive ? 'g' : 'gi';
    const regex = new RegExp(findText.replace(/[.*+?^${}()|[\]\\]/g, '\\$&'), replaceAll ? flags : caseSensitive ? '' : 'i');

    let count = 0;
    this.outputText = inputText.replace(regex, (match: string) => {
      count++;
      return replaceWith ?? '';
    });
    this.replaceCount = count;
  }

  copyToClipboard(): void {
    if (this.outputText) navigator.clipboard.writeText(this.outputText);
  }

  clear(): void {
    this.form.reset({ caseSensitive: false, replaceAll: true });
    this.outputText = '';
    this.replaceCount = 0;
  }
}
