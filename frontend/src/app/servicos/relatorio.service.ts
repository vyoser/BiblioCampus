import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_URL } from '../config';
import { RelatorioDevolucoes } from '../modelos/modelos';

@Injectable({ providedIn: 'root' })
export class RelatorioService {
  private http = inject(HttpClient);

  devolucoes(inicio: string | null, fim: string | null): Observable<RelatorioDevolucoes> {
    let params = new HttpParams();
    if (inicio) params = params.set('inicio', inicio);
    if (fim) params = params.set('fim', fim);
    return this.http.get<RelatorioDevolucoes>(`${API_URL}/relatorios/devolucoes`, { params });
  }
}
