import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CommentService } from '../../../core/services/comment.service';
import { AuthService } from '../../../core/services/auth.service';
import { Comment } from '../../../core/models/comment.models';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-comments',
  standalone: false,
  templateUrl: './comments.component.html',
  styleUrls: ['./comments.component.scss'],
})
export class CommentsComponent implements OnInit {
  @Input() blogPostId?: number;
  @Input() lessonId?: number;

  comments: Comment[] = [];
  isLoading = true;
  isSubmitting = false;
  replyingTo: number | null = null;

  commentForm: FormGroup;
  replyForm: FormGroup;

  constructor(
    private commentService: CommentService,
    private auth: AuthService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar
  ) {
    this.commentForm = this.fb.group({ content: ['', [Validators.required, Validators.maxLength(2000)]] });
    this.replyForm = this.fb.group({ content: ['', [Validators.required, Validators.maxLength(2000)]] });
  }

  ngOnInit(): void {
    this.loadComments();
  }

  get isLoggedIn(): boolean { return this.auth.isLoggedIn; }

  loadComments(): void {
    this.commentService.getComments({ blogPostId: this.blogPostId, lessonId: this.lessonId }).subscribe({
      next: (comments) => { this.comments = comments; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  submitComment(): void {
    if (this.commentForm.invalid || this.isSubmitting) return;
    this.isSubmitting = true;
    this.commentService.createComment({
      content: this.commentForm.value.content,
      blogPostId: this.blogPostId,
      lessonId: this.lessonId,
    }).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        this.commentForm.reset();
        this.snackBar.open(res.message, 'Close', { duration: 4000 });
      },
      error: () => { this.isSubmitting = false; },
    });
  }

  submitReply(parentId: number): void {
    if (this.replyForm.invalid || this.isSubmitting) return;
    this.isSubmitting = true;
    this.commentService.createComment({
      content: this.replyForm.value.content,
      blogPostId: this.blogPostId,
      lessonId: this.lessonId,
      parentCommentId: parentId,
    }).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        this.replyForm.reset();
        this.replyingTo = null;
        this.snackBar.open(res.message, 'Close', { duration: 4000 });
      },
      error: () => { this.isSubmitting = false; },
    });
  }

  toggleReply(id: number): void {
    this.replyingTo = this.replyingTo === id ? null : id;
  }
}
