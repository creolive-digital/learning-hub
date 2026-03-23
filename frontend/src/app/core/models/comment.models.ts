export interface Comment {
  id: number;
  content: string;
  authorId: string;
  authorName: string;
  authorAvatarUrl?: string;
  parentCommentId?: number;
  blogPostId?: number;
  lessonId?: number;
  isEdited: boolean;
  status: string;
  createdAt: string;
  replies: Comment[];
}

export interface CreateComment {
  content: string;
  blogPostId?: number;
  lessonId?: number;
  parentCommentId?: number;
  website?: string; // honeypot
}
