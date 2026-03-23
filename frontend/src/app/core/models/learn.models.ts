export interface Topic {
  id: number;
  title: string;
  titleSi: string;
  slug: string;
  description: string;
  descriptionSi: string;
  coverImageUrl?: string;
  sortOrder: number;
  lessonCount: number;
  completedLessons: number;
  language: string;
}

export interface LessonSummary {
  id: number;
  title: string;
  titleSi: string;
  slug: string;
  summary?: string;
  thumbnailUrl?: string;
  isPremium: boolean;
  isCompleted: boolean;
  sortOrder: number;
  durationMinutes: number;
  language: string;
}

export interface LessonDetail {
  id: number;
  title: string;
  titleSi: string;
  slug: string;
  content: string;
  contentSi: string;
  summary?: string;
  thumbnailUrl?: string;
  isPremium: boolean;
  isCompleted: boolean;
  sortOrder: number;
  durationMinutes: number;
  language: string;
  topic: Topic;
}

export interface TopicDetail extends Topic {
  lessons: LessonSummary[];
  progressPercent: number;
}
