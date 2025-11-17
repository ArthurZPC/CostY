import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { STTResponse } from '../models/STTResponse';
import { Observable } from 'rxjs';
import { AiParserResponse } from '../models/aiParserResponse';

@Injectable({
  providedIn: 'root'
})
export class AiApiService {

  baseUrl = import.meta.env.NG_APP_AI_SERVICE_URL;

  constructor(private httpClient: HttpClient) { }

  parseText(text: string) : Observable<AiParserResponse> {
    return this.httpClient.get<AiParserResponse>(`${this.baseUrl}/parseText?userInput=${text}`)
  }

  parseVoice(file: Blob): Observable<STTResponse> {
    const form = new FormData();
    form.append('audioFile', file, 'voice.wav');
    return this.httpClient.post<STTResponse>(`${this.baseUrl}/parseVoice`, form);
  }
}
