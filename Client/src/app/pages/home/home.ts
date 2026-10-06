import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Header } from '../../shared/components/header/header';
import { ProjectService } from '../../SERVICE/API/Project/project.service';
import { PostService } from '../../SERVICE/API/post/post.service';
import { RouterLink } from '@angular/router';
import { Architecture } from '../../shared/components/architecture/architecture';
import { Footer } from '../../shared/components/footer/footer';

@Component({
  imports: [Header, CommonModule, RouterLink, Architecture, Footer],
  selector: 'app-home',
  styleUrl: './home.scss',
  templateUrl: './home.html',
})
export class Home implements OnInit {
  private readonly projectService = inject(ProjectService);
  private readonly postService = inject(PostService);

  data_projects = signal<Project[]>([]);
  data_posts = signal<Post[]>([]);

  ngOnInit(): void {
    this.getDatas();
  }

    getDatas(): void {
        this.projectService.GetProjects().subscribe({
            next: response => {

            if (!Array.isArray(response?.projects)) {
                return;
            }

            this.data_projects.set(response.projects);
            },
            error: error => console.error('Projects:', error)
        });

        this.postService.GetPosts().subscribe({
            next: response => {

            if (!Array.isArray(response?.posts)) {
                return;
            }

            this.data_posts.set(response.posts);
            },
            error: error => console.error('Posts:', error)
        });
    }

    scrollPosts(container: HTMLElement, direction: number): void {
        const card = container.querySelector<HTMLElement>(
            '.home_media_post_object'
        );

        if (!card) return;

        const gap = parseFloat(getComputedStyle(container).columnGap) || 0;

        container.scrollBy({
            left: (card.getBoundingClientRect().width + gap) * direction,
            behavior: 'smooth'
        });
    }
}