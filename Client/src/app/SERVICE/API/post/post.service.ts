import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})

export class PostService {
    http = inject(HttpClient)
    constructor() { }


    GetPosts(){
        return this.http.get<{posts: Post[]}>(`/api/home/post`,
            {
                withCredentials: true
            }
        );
    }
}