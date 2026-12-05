import { Component, input } from '@angular/core';
import { Program } from './catalog';

@Component({
  selector: 'fs-course-art',
  host: { 'aria-hidden': 'true' },
  template: `
  <div class="art-card" [class.art-ielts]="program() === 'ielts'">
    <div class="art-orb"></div>
    <div class="art-grid"></div>

    <div class="art-top">
      <span class="art-pill">{{program() === 'toeic' ? 'TOEIC' : 'IELTS'}}</span>
      <span class="art-badge">{{program() === 'toeic' ? '650+' : '6.5+'}}</span>
    </div>

    @if (program() === 'toeic') {
      <div class="art-visual">
        <div class="art-wave" aria-hidden="true">
          <i style="--h:36%;--d:0s"></i>
          <i style="--h:72%;--d:.12s"></i>
          <i style="--h:100%;--d:.24s"></i>
          <i style="--h:58%;--d:.36s"></i>
          <i style="--h:88%;--d:.18s"></i>
          <i style="--h:44%;--d:.3s"></i>
          <i style="--h:78%;--d:.08s"></i>
        </div>
        <div class="art-caption">
          <strong>Listening &amp; Reading</strong>
          <span>Part 1–7 · Lộ trình chặng</span>
        </div>
      </div>
    } @else {
      <div class="art-visual">
        <div class="art-bars" aria-hidden="true">
          <span><b style="--w:82%"></b><small>L</small></span>
          <span><b style="--w:74%"></b><small>R</small></span>
          <span><b style="--w:66%"></b><small>W</small></span>
          <span><b style="--w:78%"></b><small>S</small></span>
        </div>
        <div class="art-caption">
          <strong>Academic 4 Kỹ năng</strong>
          <span>Nghe · Đọc · Viết · Nói</span>
        </div>
      </div>
    }
  </div>`
})
export class CourseArt {
  readonly program = input.required<Program>();
}
