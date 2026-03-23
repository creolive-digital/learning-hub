import { Component, OnDestroy, OnInit } from '@angular/core';

@Component({
  selector: 'app-mind-relaxing',
  standalone: false,
  templateUrl: './mind-relaxing.component.html',
  styleUrls: ['./mind-relaxing.component.scss'],
})
export class MindRelaxingComponent implements OnInit, OnDestroy {
  phase: 'inhale' | 'hold' | 'exhale' | 'pause' = 'inhale';
  phaseLabel = 'Inhale';
  countdown = 4;
  progress = 0;
  isRunning = false;
  sessionSeconds = 0;

  private cycleTimer: ReturnType<typeof setTimeout> | null = null;
  private sessionTimer: ReturnType<typeof setInterval> | null = null;

  readonly phases: { name: 'inhale' | 'hold' | 'exhale' | 'pause'; label: string; duration: number; color: string }[] = [
    { name: 'inhale', label: 'Inhale', duration: 4, color: '#4f46e5' },
    { name: 'hold', label: 'Hold', duration: 4, color: '#7c3aed' },
    { name: 'exhale', label: 'Exhale', duration: 6, color: '#059669' },
    { name: 'pause', label: 'Pause', duration: 2, color: '#0284c7' },
  ];
  currentPhaseIndex = 0;

  ngOnInit(): void {}

  ngOnDestroy(): void {
    this.stopSession();
  }

  get sessionTime(): string {
    const m = Math.floor(this.sessionSeconds / 60);
    const s = this.sessionSeconds % 60;
    return `${m}:${s.toString().padStart(2, '0')}`;
  }

  startSession(): void {
    this.isRunning = true;
    this.currentPhaseIndex = 0;
    this.sessionSeconds = 0;
    this.sessionTimer = setInterval(() => this.sessionSeconds++, 1000);
    this.runPhase();
  }

  stopSession(): void {
    this.isRunning = false;
    if (this.cycleTimer) clearTimeout(this.cycleTimer);
    if (this.sessionTimer) clearInterval(this.sessionTimer);
    this.phase = 'inhale';
    this.phaseLabel = 'Inhale';
    this.countdown = 4;
    this.progress = 0;
  }

  private runPhase(): void {
    if (!this.isRunning) return;
    const currentPhase = this.phases[this.currentPhaseIndex];
    this.phase = currentPhase.name;
    this.phaseLabel = currentPhase.label;
    this.countdown = currentPhase.duration;
    this.progress = 0;

    const tick = () => {
      if (!this.isRunning) return;
      this.countdown--;
      this.progress = ((currentPhase.duration - this.countdown) / currentPhase.duration) * 100;

      if (this.countdown > 0) {
        this.cycleTimer = setTimeout(tick, 1000);
      } else {
        this.currentPhaseIndex = (this.currentPhaseIndex + 1) % this.phases.length;
        this.cycleTimer = setTimeout(() => this.runPhase(), 100);
      }
    };

    this.cycleTimer = setTimeout(tick, 1000);
  }
}
