import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root', standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.component.html', styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  patients: any[] = [];
  clinicians: any[] = [];
  selectedId = 'P-1001';
  assessment: any = null;
  sessionId = crypto.randomUUID();
  message = 'What NG12 factors elevate risk?';
  chat: any = null;
  busy = signal(false);
  error = signal('');
  apiOnline = signal<boolean | null>(null);
  constructor(private http: HttpClient) {}
  ngOnInit() {
    this.http.get(environment.apiBaseUrl + '/health', { responseType: 'text' }).subscribe({
      next: () => this.apiOnline.set(true), error: () => this.apiOnline.set(false)
    });
    this.http.get<any[]>(environment.apiBaseUrl + '/api/patients').subscribe(p => this.patients = p);
    this.http.get<any[]>(environment.apiBaseUrl + '/api/clinicians').subscribe(c => this.clinicians = c);
  }
  assess() {
    this.busy.set(true); this.error.set('');
    this.http.post(environment.apiBaseUrl + `/api/patients/${this.selectedId}/assess`, {}).subscribe({
      next: a => { this.assessment = a; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  ask() {
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + '/api/chat', { sessionId: this.sessionId, message: this.message }).subscribe({
      next: c => { this.chat = c; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
}
