import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class VoiceRecorderService {
  private audioCtx!: AudioContext;
  private stream!: MediaStream;
  private workletNode!: AudioWorkletNode;
  private buffers: Float32Array[] = [];
  private readonly sampleRate = 16000;

  async start(): Promise<void> {
    this.buffers = [];
    this.stream = await navigator.mediaDevices.getUserMedia({ audio: true });

    this.audioCtx = new AudioContext({ sampleRate: this.sampleRate });
    await this.audioCtx.audioWorklet.addModule('/assets/recorder-worklet.js');

    const source = this.audioCtx.createMediaStreamSource(this.stream);
    this.workletNode = new AudioWorkletNode(this.audioCtx, 'recorder-processor');

    // слушаем сообщения от worklet
    this.workletNode.port.onmessage = (event) => {
      this.buffers.push(event.data);
    };

    source.connect(this.workletNode);
    this.workletNode.connect(this.audioCtx.destination);
  }

  stop(): Blob {
    this.workletNode.disconnect();
    this.audioCtx.close();
    this.stream.getTracks().forEach(t => t.stop());

    const totalLength = this.buffers.reduce((sum, b) => sum + b.length, 0);
    const merged = new Float32Array(totalLength);
    let offset = 0;
    for (const b of this.buffers) {
      merged.set(b, offset);
      offset += b.length;
    }

    return this.encodeWAV([merged], this.sampleRate);
  }

  private floatTo16BitPCM(float32Array: Float32Array): Int16Array {
    const out = new Int16Array(float32Array.length);
    for (let i = 0; i < float32Array.length; i++) {
      const s = Math.max(-1, Math.min(1, float32Array[i]));
      out[i] = s < 0 ? s * 0x8000 : s * 0x7FFF;
    }
    return out;
  }

  private encodeWAV(channelsData: Float32Array[], sampleRate: number): Blob {
    const numChannels = 1;
    const pcm16 = this.floatTo16BitPCM(channelsData[0]);
    const byteRate = sampleRate * numChannels * 2;
    const blockAlign = numChannels * 2;
    const dataSize = pcm16.length * 2;

    const buffer = new ArrayBuffer(44 + dataSize);
    const view = new DataView(buffer);
    let offset = 0;
    const writeString = (s: string) => { for (let i = 0; i < s.length; i++) view.setUint8(offset++, s.charCodeAt(i)); };

    writeString('RIFF');
    view.setUint32(offset, 36 + dataSize, true); offset += 4;
    writeString('WAVE');

    writeString('fmt ');
    view.setUint32(offset, 16, true); offset += 4;
    view.setUint16(offset, 1, true); offset += 2;
    view.setUint16(offset, numChannels, true); offset += 2;
    view.setUint32(offset, sampleRate, true); offset += 4;
    view.setUint32(offset, byteRate, true); offset += 4;
    view.setUint16(offset, blockAlign, true); offset += 2;
    view.setUint16(offset, 16, true); offset += 2;

    writeString('data');
    view.setUint32(offset, dataSize, true); offset += 4;

    for (let i = 0; i < pcm16.length; i++, offset += 2) view.setInt16(offset, pcm16[i], true);

    return new Blob([view], { type: 'audio/wav' });
  }
}