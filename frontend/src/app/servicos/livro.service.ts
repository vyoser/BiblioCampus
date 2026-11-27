import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { Livro, LivroEntrada } from '../modelos/modelos';

@Injectable({ providedIn: 'root' })
export class LivroService {
  private http = inject(HttpClient);
  private url = `${API_URL}/livros`;

  listar(): Observable<Livro[]> {
    return this.http.get<Livro[]>(this.url);
  }

  obter(id: number): Observable<Livro> {
    return this.http.get<Livro>(`${this.url}/${id}`);
  }

  criar(dados: LivroEntrada): Observable<Livro> {
    return this.http.post<Livro>(this.url, dados);
  }

  atualizar(id: number, dados: LivroEntrada): Observable<void> {
    return this.http.put<void>(`${this.url}/${id}`, dados);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
