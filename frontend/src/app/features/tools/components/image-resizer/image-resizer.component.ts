import { Component, ElementRef, ViewChild } from '@angular/core';

@Component({
  selector: 'app-image-resizer',
  standalone: false,
  templateUrl: './image-resizer.component.html',
  styleUrls: ['./image-resizer.component.scss'],
})
export class ImageResizerComponent {
  @ViewChild('canvas') canvasRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('fileInput') fileInputRef!: ElementRef<HTMLInputElement>;

  originalImage: HTMLImageElement | null = null;
  originalWidth = 0;
  originalHeight = 0;
  targetWidth = 0;
  targetHeight = 0;
  quality = 85;
  outputFormat: 'image/jpeg' | 'image/png' | 'image/webp' = 'image/jpeg';
  maintainAspectRatio = true;
  outputUrl: string | null = null;
  outputSize = 0;
  isProcessing = false;

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    const img = new Image();
    img.onload = () => {
      this.originalImage = img;
      this.originalWidth = img.naturalWidth;
      this.originalHeight = img.naturalHeight;
      this.targetWidth = img.naturalWidth;
      this.targetHeight = img.naturalHeight;
      this.outputUrl = null;
    };
    img.src = URL.createObjectURL(file);
  }

  onWidthChange(): void {
    if (this.maintainAspectRatio && this.originalWidth > 0) {
      const ratio = this.originalHeight / this.originalWidth;
      this.targetHeight = Math.round(this.targetWidth * ratio);
    }
  }

  onHeightChange(): void {
    if (this.maintainAspectRatio && this.originalHeight > 0) {
      const ratio = this.originalWidth / this.originalHeight;
      this.targetWidth = Math.round(this.targetHeight * ratio);
    }
  }

  resize(): void {
    if (!this.originalImage || !this.canvasRef) return;
    this.isProcessing = true;
    const canvas = this.canvasRef.nativeElement;
    canvas.width = this.targetWidth;
    canvas.height = this.targetHeight;
    const ctx = canvas.getContext('2d')!;
    ctx.drawImage(this.originalImage, 0, 0, this.targetWidth, this.targetHeight);

    this.outputUrl = canvas.toDataURL(this.outputFormat, this.quality / 100);
    // Estimate size from base64
    this.outputSize = Math.round((this.outputUrl.length * 3) / 4 / 1024);
    this.isProcessing = false;
  }

  download(): void {
    if (!this.outputUrl) return;
    const a = document.createElement('a');
    a.href = this.outputUrl;
    const ext = this.outputFormat.split('/')[1];
    a.download = `resized-image.${ext}`;
    a.click();
  }
}
