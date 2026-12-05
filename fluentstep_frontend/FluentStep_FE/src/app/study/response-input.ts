import { Component, Input, OnChanges, OnDestroy, SimpleChanges, output } from '@angular/core';
import { Question, listeningClips } from './catalog';

async function audioDatabase(): Promise<IDBDatabase> {
  return new Promise((resolve, reject) => {
    const req = indexedDB.open('fluentstep-recordings', 1);
    req.onupgradeneeded = () => req.result.createObjectStore('clips');
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });
}
async function saveAudio(blob: Blob) {
  const db = await audioDatabase();
  const key = crypto.randomUUID();
  try {
    await new Promise<void>((resolve, reject) => {
      const tx = db.transaction('clips', 'readwrite');
      tx.objectStore('clips').put(blob, key);
      tx.oncomplete = () => resolve();
      tx.onabort = () => reject(tx.error);
      tx.onerror = () => reject(tx.error);
    });
    return key;
  } finally { db.close(); }
}
async function readAudio(key: string): Promise<Blob | undefined> {
  const db = await audioDatabase();
  try {
    return await new Promise<Blob | undefined>((resolve, reject) => {
      const req = db.transaction('clips').objectStore('clips').get(key);
      req.onsuccess = () => resolve(req.result);
      req.onerror = () => reject(req.error);
    });
  } finally { db.close(); }
}
@Component({
  selector: 'fs-response',
  template: `
    @if (q.skill === 'Listening') {
      @if (clips.get(q.material); as clip) {
        <p>Nghe đoạn tiếng Anh</p><audio controls preload="metadata" [src]="clip" aria-label="Nghe đoạn tiếng Anh" (error)="speechError=true"></audio>
      } @else {
        <button class="sound" [class.playing]="speaking" type="button" (click)="play()">
          <span aria-hidden="true">{{speaking ? '■' : '▶'}}</span>
          <span>{{speaking ? 'Đang phát âm thanh...' : 'Nghe đoạn tiếng Anh'}}</span>
          <span class="mini-eq" aria-hidden="true"><i></i><i></i><i></i><i></i></span>
        </button>
      }
      @if (speechError) { <details><summary>Trình duyệt chưa phát được âm thanh · Xem transcript</summary><p lang="en">{{q.material}}</p></details> }
    }
    @if (q.skill === 'Writing') {
      <label>Bài viết của bạn<textarea rows="7" [readOnly]="readonly" [value]="value" (input)="answered.emit($any($event.target).value)"></textarea></label>
      <small>{{words}} từ</small>
    } @else if (q.skill === 'Speaking') {
      @if (audioUrl) { <audio controls [src]="audioUrl" aria-label="Nghe lại bài nói"></audio> }
      @if (!readonly) {
        <div class="actions"><button type="button" class="btn outline" (click)="record()" [disabled]="busy">{{recording ? 'Dừng và lưu' : (value ? 'Ghi âm lại' : 'Ghi âm bài nói')}}</button>
        <label class="upload">Chọn tệp ghi âm<input type="file" accept="audio/*" [disabled]="recording || busy" (change)="upload($event)" /></label></div>
      }
      @if (message) { <p role="status">{{message}}</p> }
    } @else {
      <div class="answers" role="group" aria-label="Các phương án trả lời">
        @for (choice of q.options; track $index; let i = $index) {
          <button type="button" [class.chosen]="value === '' + i" [attr.aria-pressed]="value === '' + i" [disabled]="readonly" (click)="answered.emit('' + i)">
            <b>{{letters[i]}}</b><span lang="en">{{choice}}</span>
          </button>
        }
      </div>
    }`
})
export class ResponseInput implements OnChanges, OnDestroy {
  @Input({ required: true }) q!: Question;
  @Input() value = '';
  @Input() readonly = false;
  readonly answered = output<string>();
  readonly letters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
  readonly clips = listeningClips;
  speechError = false;
  speaking = false;
  recording = false;
  busy = false;
  message = '';
  audioUrl = '';
  private recorder?: MediaRecorder;
  private generation = 0;
  get words() { return this.value.trim().split(/\s+/).filter(Boolean).length; }
  ngOnChanges(changes: SimpleChanges) {
    if (changes['q'] && changes['q'].previousValue?.id !== this.q.id) {
      this.release();
      this.message = '';
      this.speechError = false;
    }
    if (this.q.skill === 'Speaking' && (changes['value'] || changes['q'])) void this.loadAudio();
  }
  private async loadAudio() {
    const key = this.value;
    if (this.audioUrl) URL.revokeObjectURL(this.audioUrl);
    this.audioUrl = '';
    if (!key) return;
    const generation = this.generation;
    try {
      const blob = await readAudio(key);
      if (generation === this.generation && this.value === key) {
        if (blob) this.audioUrl = URL.createObjectURL(blob);
        else this.message = 'Tệp ghi âm không còn trên thiết bị này.';
      }
    } catch { this.message = 'Không mở được bản ghi trên thiết bị.'; }
  }
  play() {
    if (!window.speechSynthesis) { this.speechError = true; return; }
    if (this.speaking) {
      window.speechSynthesis.cancel();
      this.speaking = false;
      return;
    }
    window.speechSynthesis.cancel();
    const speech = new SpeechSynthesisUtterance(this.q.material);
    speech.lang = 'en-US';
    speech.rate = 0.9;
    speech.onstart = () => { this.speaking = true; };
    speech.onend = () => { this.speaking = false; };
    speech.onerror = e => {
      this.speaking = false;
      if (e.error !== 'interrupted' && e.error !== 'canceled') this.speechError = true;
    };
    window.speechSynthesis.speak(speech);
  }
  async record() {
    if (this.recording) { this.recorder?.stop(); this.recording = false; this.busy = true; return; }
    const generation = this.generation;
    this.message = '';
    this.busy = true;
    let stream: MediaStream | undefined;
    try {
      stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      if (generation !== this.generation) { stream.getTracks().forEach(t => t.stop()); return; }
      const recorder = new MediaRecorder(stream);
      const chunks: Blob[] = [];
      recorder.ondataavailable = e => chunks.push(e.data);
      recorder.onstop = () => {
        recorder.stream.getTracks().forEach(t => t.stop());
        if (generation === this.generation) void this.storeClip(new Blob(chunks, { type: recorder.mimeType }), generation);
      };
      recorder.start();
      this.recorder = recorder;
      this.recording = true;
    } catch {
      stream?.getTracks().forEach(t => t.stop());
      this.message = 'Cho phép truy cập micro trong trình duyệt hoặc chọn một tệp ghi âm.';
    } finally { this.busy = false; }
  }
  async upload(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file) await this.storeClip(file, this.generation);
    input.value = '';
  }
  private async storeClip(blob: Blob, generation: number) {
    this.busy = true;
    try {
      const id = await saveAudio(blob);
      if (this.generation === generation) { this.answered.emit(id); this.message = 'Đã lưu bản ghi trên thiết bị.'; }
    } catch { this.message = 'Chưa lưu được bản ghi. Hãy kiểm tra dung lượng trình duyệt và thử lại.'; }
    finally { this.busy = false; }
  }
  private release() {
    this.generation++;
    if (this.recorder?.state === 'recording') this.recorder.stop();
    this.recording = false;
    this.speaking = false;
    window.speechSynthesis?.cancel();
    if (this.audioUrl) URL.revokeObjectURL(this.audioUrl);
    this.audioUrl = '';
  }
  ngOnDestroy() { this.release(); }
}
