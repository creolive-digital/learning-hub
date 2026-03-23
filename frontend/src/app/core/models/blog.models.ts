export interface BlogAuthor {
  id: string;
  fullName: string;
  avatarUrl?: string;
  bio?: string;
}

export interface BlogPostSummary {
  id: number;
  title: string;
  slug: string;
  excerpt?: string;
  coverImageUrl?: string;
  status: string;
  language: string;
  publishedAt?: string;
  viewCount: number;
  commentCount: number;
  isRead: boolean;
  author: BlogAuthor;
  categories: string[];
  tags: string[];
}

export interface BlogPostDetail extends BlogPostSummary {
  content: string;
}

export interface BlogCategory {
  id: number;
  name: string;
  slug: string;
  postCount: number;
}

export interface BlogPageResponse {
  posts: BlogPostSummary[];
  total: number;
  page: number;
  pageSize: number;
}
