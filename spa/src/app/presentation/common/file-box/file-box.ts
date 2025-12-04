import {
	Component,
	EventEmitter,
	inject,
	Input,
	OnChanges,
	Output,
	SimpleChanges,
} from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { CarouselBox } from '../carousel-box/carousel-box';

@Component({
	selector: 'app-file-box',
	imports: [CarouselBox],
	templateUrl: './file-box.html',
	styleUrl: './file-box.css',
})
export class FileBox implements OnChanges {
	@Input() id: string = '';
	@Input() type: 'image' | 'video' | 'pdf' = 'image';
	@Input() label: string = '';
	@Input() multiselect: boolean = false;
	@Input() required: boolean = false;
	@Input() disabled: boolean = false;

	@Input() url: any;
	@Output() urlChange = new EventEmitter<any>();

	@Input() file: any;
	@Output() fileChange = new EventEmitter<any>();

	@Output() delete: EventEmitter<void> = new EventEmitter();

	@Input() isValidSize: boolean = true;
	@Output() isValidSizeChange: EventEmitter<boolean> = new EventEmitter();

	private readonly modal = inject(NgbModal);
	readonly configuration = AppConfiguration;

	inputText: string = this.configuration.language.label.selectFile;
	urlSingle: any = {};
	urlMulti: any = [];
	files: any;

	private filesLoaded: any = [];

	get hasFile(): boolean {
		return this.url != undefined;
	}

	get acceptContentType(): any {
		switch (this.type) {
			case 'image':
				return this.configuration.settings.file.imgContentType;
			case 'video':
				return this.configuration.settings.file.videoContentType;
			case 'pdf':
				return this.configuration.settings.file.pdfContentType;
			default:
				return '';
		}
	}

	get acceptExtensions(): any {
		switch (this.type) {
			case 'image':
				return this.configuration.settings.file.imgExtension;
			case 'video':
				return this.configuration.settings.file.videoExtension;
			case 'pdf':
				return this.configuration.settings.file.pdfExtension;
			default:
				return '';
		}
	}

	constructor(private readonly sanitizer: DomSanitizer) {}

	ngOnChanges(changes: SimpleChanges) {
		if (!changes['url']) {
			return;
		}

		if (!this.url) {
			this.inputText = this.configuration.language.label.selectFile;
			return;
		}

		if (this.multiselect) {
			const length = Number.isNaN(this.url[0])
				? this.url.length
				: this.url[0];

			this.inputText =
				length > 1
					? `${length} ${this.configuration.language.label.filesSelected}`
					: this.configuration.language.label.fileSelected;
		} else this.inputText = this.configuration.language.label.fileSelected;
	}

	onOpenModal(modal: any): void {
		const config: any = { centered: true, size: 'lg' };

		switch (this.type) {
			case 'image':
			case 'video':
				config.scrollable = false;
				break;
			case 'pdf':
				config.scrollable = true;
				break;
		}

		this.modal.open(modal, config);
	}

	onDeleteFile() {
		this.onUrlChange(undefined);
		this.onFileChange(undefined);

		this.urlSingle = {};
		this.urlMulti = [];
		this.filesLoaded = [];

		this.delete.emit();
	}

	onSanitizeUrl(url: string): SafeResourceUrl {
		return this.sanitizer.bypassSecurityTrustResourceUrl(url);
	}

	async onSetFile(load: FileList | null) {
		if (load == null) {
			this.onDeleteFile();
			return;
		}

		if (load.length == 0) {
			this.onDeleteFile();
			return;
		}

		this.multiselect
			? await this.onLoadMultiSelection(load)
			: await this.onLoadSingleSelection(load[0]);
	}

	private async onLoadSingleSelection(file: File | undefined) {
		if (!file) {
			return;
		}

		return new Promise<void>((resolve) => {
			this.validateSize(file.size / 1024);

			if (!this.isValidSize) {
				return;
			}

			const reader = new FileReader();

			reader.onload = () =>
				(this.urlSingle = this.onSanitizeUrl(
					reader.result?.toString() ?? '',
				));

			reader.readAsDataURL(file);

			this.onUrlChange(this.urlSingle);
			this.onFileChange(file);

			resolve();
		});
	}

	private onLoadMultiSelection(files: FileList) {
		return new Promise<void>((resolve) => {
			this.onDeleteFile();

			this.isValidSize = true;

			for (let i = 0; i < files.length; i++) {
				const file = files[i];

				if (!file) {
					continue;
				}

				this.validateSize(file.size / 1024);

				if (!this.isValidSize) {
					continue;
				}

				this.filesLoaded.push(file);
			}

			if (this.filesLoaded.length <= 0) {
				this.onDeleteFile();
				return;
			}

			this.urlMulti = [this.filesLoaded.length];

			for (let j = 0; j < this.filesLoaded.length; j++) {
				const file: File | undefined = this.filesLoaded[j];

				if (!file) {
					continue;
				}

				const reader = new FileReader();
				reader.onload = () =>
					(this.urlMulti[j] = this.onSanitizeUrl(
						reader.result?.toString() ?? '',
					));
				reader.readAsDataURL(file);
			}

			this.onUrlChange(this.urlMulti);
			this.onFileChange(this.filesLoaded);

			resolve();
		});
	}

	private validateSize(size: number) {
		switch (this.type) {
			case 'image':
				this.isValidSize =
					size <= this.configuration.settings.file.imgMaxSize;
				break;
			case 'video':
				this.isValidSize =
					size <= this.configuration.settings.file.videoMaxSize;
				break;
			case 'pdf':
				this.isValidSize =
					size <= this.configuration.settings.file.pdfMaxSize;
				break;
		}

		if (!this.isValidSize) {
			this.onDeleteFile();
			this.isValidSizeChange.emit(this.isValidSize);
		}
	}

	private onUrlChange(value: any): void {
		this.url = value;
		this.urlChange.emit(this.url);
	}

	private onFileChange(value: any): void {
		this.file = value;
		this.fileChange.emit(this.file);
		this.isValidSizeChange.emit(this.isValidSize);
	}
}
