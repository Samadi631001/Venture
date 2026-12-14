import { NgClass } from '@angular/common';
import { ModalConfig } from './modal.config'
import { Component, EventEmitter, Input, Output, OnDestroy, signal } from '@angular/core'
import {Modal} from 'bootstrap';

@Component({
    selector: 'app-modal',
    templateUrl: './modal.html',
    standalone: true,
})
export class ModalComponent implements OnDestroy {
    @Input() set config(value: ModalConfig) {
        this.modalConfig.set(value)
    }

    public modalConfig = signal<ModalConfig>({} as ModalConfig)

    @Output() submited = new EventEmitter<any>()
    @Output() onModalHide = new EventEmitter()

    private dialog?: Modal;

    ngOnDestroy(): void {
        this.dialog?.hide();
        this.dialog?.dispose();
    }

    open() {
        const config = this.modalConfig()
        switch (config.size) {
            case 'large':
                this.modalConfig.update(c => ({ ...c, size: 'modal-lg'}))
                break
            case 'full':
                this.modalConfig.update(c => ({ ...c, size: 'modal-full-width' }))
                break
        }
        this.dialog = Modal.getOrCreateInstance(document.getElementById(config.id)!);
        this.dialog.show();
    }

    submit(action: any) { this.submited.emit(action); }

    close() {
        this.onModalHide.emit();
        this.dialog?.hide();
    }
}
