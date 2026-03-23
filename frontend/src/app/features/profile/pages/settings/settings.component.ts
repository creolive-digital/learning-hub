import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProfileService, UserProfile } from '../../../../core/services/profile.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-profile-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrls: ['./settings.component.scss'],
})
export class ProfileSettingsComponent implements OnInit {
  form: FormGroup;
  isLoading = true;
  isSaving = false;

  constructor(
    private fb: FormBuilder,
    private profileService: ProfileService,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      firstName: ['', [Validators.required, Validators.maxLength(50)]],
      lastName: ['', Validators.maxLength(50)],
      bio: ['', Validators.maxLength(500)],
      avatarUrl: [''],
      preferredLanguage: ['EN'],
    });
  }

  ngOnInit(): void {
    this.profileService.getProfile().subscribe({
      next: (profile) => {
        this.form.patchValue(profile);
        this.isLoading = false;
      },
      error: () => { this.isLoading = false; },
    });
  }

  onSubmit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.isSaving = true;
    this.profileService.updateProfile(this.form.value).subscribe({
      next: () => { this.isSaving = false; this.snackBar.open('Profile updated!', 'Close', { duration: 3000 }); },
      error: () => { this.isSaving = false; this.snackBar.open('Failed to update profile.', 'Close', { duration: 3000 }); },
    });
  }
}
